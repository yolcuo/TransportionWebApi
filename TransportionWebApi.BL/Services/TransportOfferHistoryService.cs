using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportOfferHistory;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services;

public class TransportOfferHistoryService : ITransportOfferHistoryService
{
    private readonly IGenericRepository<TransportOfferHistory> repo;
    private readonly IGenericRepository<Transport> transports;
    private readonly IGenericRepository<PriceCalculation> calculations;
    private readonly IUnitOfWork uow;

    private readonly ICurrentUserService _currentUserService;

    private readonly ITransportOfferDocumentService _offerDocumentService;

    private readonly IGenericRepository<TransportOfferDocument> _offerDocument;

    private readonly IGenericRepository<TransportOfferEmail> _offerEmail;

    public TransportOfferHistoryService(
        IGenericRepository<TransportOfferHistory> repo,
        IGenericRepository<Transport> transports,
        IGenericRepository<PriceCalculation> calculations,
        IUnitOfWork uow,
        ICurrentUserService currentUserService,
        ITransportOfferDocumentService offerDocumentService,
        IGenericRepository<TransportOfferDocument> offerDocument,
        IGenericRepository<TransportOfferEmail> offerEmail)
    {
        this.repo = repo;
        this.transports = transports;
        this.calculations = calculations;
        this.uow = uow;

        _currentUserService = currentUserService;
        _offerDocumentService = offerDocumentService;
        _offerDocument = offerDocument;
        _offerEmail = offerEmail;
    }

    #region Get

    public async Task<TransportOfferHistoryDto?> GetByIdAsync(
        Guid id)
    {
        var entity = await repo.GetByIdAsync(id);

        if (entity == null)
            return null;

        var dto = Map(entity);

        await FillHasPdfAsync(dto);

        return dto;
    }

    public async Task<List<TransportOfferHistoryDto>> GetAllAsync(
        Guid transportId)
    {
        var entities = await repo.GetAllAsync(
            x => x.TransportId == transportId);

        var result = entities
            .OrderByDescending(x => x.CreatedDate)
            .Select(Map)
            .ToList();

        foreach (var dto in result)
        {
            await FillHasPdfAsync(dto);
        }

        return result;
    }

    #endregion

    #region Create

    public async Task<TransportOfferHistoryDto> AddAsync(
        CreateTransportOfferHistoryDto request)
    {
        await uow.BeginTransactionAsync(
            IsolationLevel.Serializable);

        try
        {
            var result = await AddCoreAsync(request);

            result.HasPdf = true;

            await uow.CommitTransactionAsync();

            return result;
        }
        catch
        {
            await uow.RollbackTransactionAsync();

            throw;
        }
    }

    private async Task<TransportOfferHistoryDto> AddCoreAsync(
        CreateTransportOfferHistoryDto request)
    {
        var transport = await transports.GetByIdAsync(
            request.TransportId)
            ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);

        if (transport.Status is
            TransportStatus.Completed or
            TransportStatus.Cancelled)
        {
            throw new ConflictException(
                ApiMessageKeys.TransportClosed);
        }

        if (request.OfferedAmount < 0 ||
            request.OfferedAmount > 999999999999.99m ||
            (request.ChangeReason.HasValue &&
             !Enum.IsDefined(request.ChangeReason.Value)))
        {
            throw new ValidationException(
                ApiMessageKeys.InvalidOffer);
        }

        var calculation = await calculations.GetAsync(
            x => x.TransportId == transport.Id &&
                 x.IsCurrent)
            ?? throw new ConflictException(
                ApiMessageKeys.CalculatePriceFirst);

        var entity = new TransportOfferHistory
        {
            Id = Guid.NewGuid(),

            TransportId = transport.Id,

            PriceCalculationId = calculation.Id,

            CalculatedAmount = calculation.TotalAmount,

            OfferedAmount = Math.Round(
                request.OfferedAmount,
                2,
                MidpointRounding.AwayFromZero),

            PreviousOfferedAmount = transport.OfferedAmount,

            ChangeReason = request.ChangeReason,

            ChangeReasonDetail =
                request.ChangeReasonDetail?.Trim(),

            OfferStatus = OfferStatus.Draft
        };

        // Offer

        await repo.AddAsync(entity);

        // Immutable PDF and snapshot

        await _offerDocumentService.CreateAsync(entity);

        // Transport offered amount

        transport.OfferedAmount = entity.OfferedAmount;

        transports.Update(transport);

        // Save all changes

        await uow.SaveChangesAsync();

        return Map(entity);
    }

    #endregion

    #region Update Status

    public async Task<TransportOfferHistoryDto?> UpdateStatusAsync(
        Guid id,
        UpdateOfferStatusDto request)
    {
        await uow.BeginTransactionAsync(
            IsolationLevel.Serializable);

        try
        {
            var result = await UpdateStatusCoreAsync(
                id,
                request);

            if (result != null)
            {
                await FillHasPdfAsync(result);
            }

            await uow.CommitTransactionAsync();

            return result;
        }
        catch
        {
            await uow.RollbackTransactionAsync();

            throw;
        }
    }

    private async Task<TransportOfferHistoryDto?> UpdateStatusCoreAsync(
        Guid id,
        UpdateOfferStatusDto request)
    {
        // Permission check

        var requiredPermission = request.OfferStatus switch
        {
            OfferStatus.Sent =>
                PermissionCodes.TransportOfferSend,

            OfferStatus.Approved =>
                PermissionCodes.TransportOfferApprove,

            OfferStatus.Rejected =>
                PermissionCodes.TransportOfferReject,

            _ => throw new ValidationException(
                ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.OfferStatus)
        };

        if (!await _currentUserService.HasPermissionAsync(
            requiredPermission))
        {
            throw new ForbiddenException(
                ApiMessageKeys.OfferStatusForbidden);
        }

        // Offer

        var entity = await repo.GetByIdAsync(id);

        if (entity == null)
            return null;

        // Sent status can only be assigned by the email service

        if (request.OfferStatus == OfferStatus.Sent)
        {
            throw new ConflictException(
                ApiMessageKeys.SendOfferViaEmail);
        }

        // Idempotent status update

        if (entity.OfferStatus == request.OfferStatus)
        {
            return Map(entity);
        }

        // Transport validation

        var transport = await transports.GetByIdAsync(
            entity.TransportId)
            ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);

        if (transport.Status is
            TransportStatus.Completed or
            TransportStatus.Cancelled)
        {
            throw new ConflictException(
                ApiMessageKeys.TransportClosed);
        }

        // Status transition validation

        if (entity.OfferStatus != OfferStatus.Sent ||
            request.OfferStatus is not
                (OfferStatus.Approved or OfferStatus.Rejected))
        {
            throw new ConflictException(
                ApiMessageKeys.InvalidOfferStatusTransition);
        }

        // Unresolved email operation check

        var hasUnresolvedEmail = await _offerEmail.AnyAsync(
            x => x.TransportOfferHistoryId == entity.Id &&
                (
                    x.Status == OfferEmailStatus.Pending ||
                    x.Status == OfferEmailStatus.Sending ||
                    x.Status == OfferEmailStatus.Unknown
                ));

        if (hasUnresolvedEmail)
        {
            throw new ConflictException(
                ApiMessageKeys.UnresolvedOfferEmail);
        }

        // Update offer status

        entity.OfferStatus = request.OfferStatus;

        repo.Update(entity);

        await uow.SaveChangesAsync();

        return Map(entity);
    }

    #endregion

    #region Pagination

    public async Task<PagedResult<TransportOfferHistoryDto>> GetPagedAsync(
        TransportOfferHistoryListRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.TransportId == Guid.Empty)
        {
            throw new ValidationException(
                ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);
        }

        if (await transports.GetByIdAsync(
            request.TransportId) == null)
        {
            throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
        }

        var search = request.Search?.Trim();

        var sortBy = request.SortBy?
            .Trim()
            .ToLowerInvariant();

        IOrderedQueryable<TransportOfferHistory> Sort<TKey>(
            IQueryable<TransportOfferHistory> query,
            Expression<Func<TransportOfferHistory, TKey>> key)
        {
            return request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);
        }

        var result = await repo.GetPagedAsync(
            request,

            query => sortBy switch
            {
                "offerstatus" =>
                    Sort(query, x => x.OfferStatus),

                "offeredamount" =>
                    Sort(query, x => x.OfferedAmount),

                "calculatedamount" =>
                    Sort(query, x => x.CalculatedAmount),

                "previousofferedamount" =>
                    Sort(query, x => x.PreviousOfferedAmount),

                null or "" or "createddate" =>
                    Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },

            x =>
                x.TransportId == request.TransportId

                && (!request.PriceCalculationId.HasValue ||
                    x.PriceCalculationId ==
                    request.PriceCalculationId.Value)

                && (!request.OfferStatus.HasValue ||
                    x.OfferStatus ==
                    request.OfferStatus.Value)

                && (!request.ChangeReason.HasValue ||
                    x.ChangeReason ==
                    request.ChangeReason.Value)

                && (string.IsNullOrEmpty(search) ||
                    (x.ChangeReasonDetail != null &&
                     x.ChangeReasonDetail.Contains(search))),

            cancellationToken);

        var dtos = result.Items
            .Select(Map)
            .ToList();

        foreach (var dto in dtos)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await FillHasPdfAsync(dto);
        }

        return result.WithItems(dtos);
    }

    #endregion

    #region Mapping

    private static TransportOfferHistoryDto Map(
        TransportOfferHistory entity)
    {
        return new TransportOfferHistoryDto
        {
            Id = entity.Id,

            CreatedDate = entity.CreatedDate,

            CreatedBy = entity.CreatedBy,

            UpdatedDate = entity.UpdatedDate,

            UpdatedBy = entity.UpdatedBy,

            TransportId = entity.TransportId,

            CalculatedAmount = entity.CalculatedAmount,

            OfferedAmount = entity.OfferedAmount,

            PreviousOfferedAmount =
                entity.PreviousOfferedAmount,

            ChangeReason = entity.ChangeReason,

            ChangeReasonDetail = entity.ChangeReasonDetail,

            OfferStatus = entity.OfferStatus,

            PriceCalculationId = entity.PriceCalculationId
        };
    }

    #endregion

    #region Helpers

    private async Task FillHasPdfAsync(
        TransportOfferHistoryDto dto)
    {
        dto.HasPdf = await _offerDocument.AnyAsync(
            x => x.TransportOfferHistoryId == dto.Id);
    }

    #endregion
}