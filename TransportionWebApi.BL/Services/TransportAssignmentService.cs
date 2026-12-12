using System.Linq.Expressions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportAssignment;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services;

public class TransportAssignmentService(IGenericRepository<TransportAssignment> transportAssignmentRepo, IGenericRepository<Transport> transportRepo, IGenericRepository<Company> companyRepo, IGenericRepository<CompanyAddress> companyAddressRepo, IUnitOfWork unitOfWork) : ITransportAssignmentService
{
    private async Task Parent(Guid id, bool edit = false)
    {
        var t = await transportRepo.GetByIdAsync(id) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
        if (edit && t.Status is TransportStatus.Completed or TransportStatus.Cancelled) throw new ConflictException(ApiMessageKeys.TransportClosed);
    }
    public async Task<TransportAssignmentDto?> GetByIdAsync(Guid id)
    {
        var x = await transportAssignmentRepo.GetByIdAsync(id);
        return x == null ? null : await Map(x);
    }
    public async Task<List<TransportAssignmentDto>> GetAllAsync(Guid transportId)
    {
        await Parent(transportId);
        var result = new List<TransportAssignmentDto>();
        foreach (var x in (await transportAssignmentRepo.GetAllAsync(x => x.TransportId == transportId)).OrderByDescending(x => x.AssignedDate)) result.Add(await Map(x));
        return result;
    }
    public async Task<TransportAssignmentDto?> GetCurrentAsync(Guid transportId)
    {
        await Parent(transportId);
        var x = await transportAssignmentRepo.GetAsync(x => x.TransportId == transportId && x.IsCurrent);
        return x == null ? null : await Map(x);
    }
    public async Task<TransportAssignmentDto> AddAsync(CreateTransportAssignmentDto request)
    {
        await Parent(request.TransportId, true);
        var company = await companyRepo.GetByIdAsync(request.CompanyId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Company);
        var address = await companyAddressRepo.GetByIdAsync(request.CompanyAddressId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CompanyAddress);
        if (address.CompanyId != company.Id) throw new ValidationException(ApiMessageKeys.CompanyAddressMismatch);
        if (request.Description?.Length > 2000 || request.ChangeReason?.Length > 1000) throw new ValidationException(ApiMessageKeys.TextTooLong);
        await unitOfWork.BeginTransactionAsync();
        TransportAssignment x;
        try
        {
            var old = await transportAssignmentRepo.GetAsync(x => x.TransportId == request.TransportId && x.IsCurrent);
            if (old != null)
            {
                if (old.CompanyId == request.CompanyId && old.CompanyAddressId == request.CompanyAddressId) throw new ConflictException(ApiMessageKeys.CompanyAddressAlreadyAssigned);
                if (string.IsNullOrWhiteSpace(request.ChangeReason)) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.ChangeReason);
                old.IsCurrent = false;
                old.UnassignedDate = DateTime.UtcNow;
                transportAssignmentRepo.Update(old);
                await unitOfWork.SaveChangesAsync();
            }
            x = new TransportAssignment { TransportId = request.TransportId, CompanyId = request.CompanyId, CompanyAddressId = request.CompanyAddressId, Description = request.Description, ChangeReason = request.ChangeReason, IsCurrent = true, AssignedDate = DateTime.UtcNow, Status = TransportAssignmentStatus.Assigned };
            await transportAssignmentRepo.AddAsync(x);

            await ResetCompanyDistanceAsync(
                request.TransportId);

            await unitOfWork.SaveChangesAsync();

            await unitOfWork.CommitTransactionAsync();
        }
        catch { await unitOfWork.RollbackTransactionAsync(); throw; }
        return await Map(x);
    }
    public async Task<TransportAssignmentDto?> UpdateStatusAsync(Guid id, UpdateTransportAssignmentStatusDto request)
    {
        var x = await transportAssignmentRepo.GetByIdAsync(id);
        if (x == null) return null;
        await Parent(x.TransportId, true);
        if (!Enum.IsDefined(request.Status) || request.Description?.Length > 2000) throw new ValidationException(ApiMessageKeys.InvalidStatusOrDescription);
        if (!x.IsCurrent) throw new ConflictException(ApiMessageKeys.HistoricalAssignment);
        if (x.Status != request.Status)
        {
            if (!(x.Status == TransportAssignmentStatus.Assigned && request.Status != TransportAssignmentStatus.Assigned) && !(x.Status == TransportAssignmentStatus.Accepted && request.Status == TransportAssignmentStatus.Cancelled)) throw new ConflictException(ApiMessageKeys.InvalidAssignmentStatusTransition);
            x.Status = request.Status;
            x.ResponseDate = DateTime.UtcNow;
            if (x.Status is TransportAssignmentStatus.Rejected
    or TransportAssignmentStatus.Cancelled)
            {
                x.IsCurrent = false;
                x.UnassignedDate = DateTime.UtcNow;

                await ResetCompanyDistanceAsync(
                    x.TransportId);
            }
        }
        x.Description = request.Description;
        transportAssignmentRepo.Update(x);
        await unitOfWork.SaveChangesAsync();
        return await Map(x);
    }
    private async Task<TransportAssignmentDto> Map(TransportAssignment x)
    {
        var company = await companyRepo.GetByIdAsync(x.CompanyId);
        return new TransportAssignmentDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            TransportId = x.TransportId,
            CompanyId = x.CompanyId,
            CompanyAddressId = x.CompanyAddressId,
            Status = x.Status,
            AssignedDate = x.AssignedDate,
            ResponseDate = x.ResponseDate,
            Description = x.Description,
            IsCurrent = x.IsCurrent,
            ChangeReason = x.ChangeReason,
            UnassignedDate = x.UnassignedDate,
            CompanyName = company?.Name ?? string.Empty,
        };
    }
    private async Task ResetCompanyDistanceAsync(
    Guid transportId)
    {
        var transport =
            await transportRepo.GetByIdAsync(transportId);

        if (transport == null)
            return;

        transport.CompanyPickupDistanceKm = null;

        transportRepo.Update(transport);
    }
    public async Task<PagedResult<TransportAssignmentDto>> GetPagedAsync(
    TransportAssignmentListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.TransportId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);

        await Parent(request.TransportId);

        var search = request.Search?.Trim();
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<TransportAssignment> Sort<TKey>(
            IQueryable<TransportAssignment> query,
            Expression<Func<TransportAssignment, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await transportAssignmentRepo.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "status" => Sort(query, x => x.Status),
                "iscurrent" => Sort(query, x => x.IsCurrent),
                "responsedate" => Sort(query, x => x.ResponseDate),
                "createddate" => Sort(query, x => x.CreatedDate),
                null or "" or "assigneddate" => Sort(query, x => x.AssignedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x => x.TransportId == request.TransportId
                && (!request.CompanyId.HasValue ||
                    x.CompanyId == request.CompanyId.Value)
                && (!request.Status.HasValue ||
                    x.Status == request.Status.Value)
                && (!request.IsCurrent.HasValue ||
                    x.IsCurrent == request.IsCurrent.Value)
                && (string.IsNullOrEmpty(search) ||
                    (x.Description != null &&
                     x.Description.Contains(search)) ||
                    (x.ChangeReason != null &&
                     x.ChangeReason.Contains(search))),
            cancellationToken);

        return await result.MapItemsAsync(Map);
    }
}
