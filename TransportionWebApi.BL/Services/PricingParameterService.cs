using TransportionWebApi.Core.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.PricingParameter;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class PricingParameterService : IPricingParameterService
{
    private readonly IGenericRepository<PricingParameter> _pricingParameter;
    private readonly IGenericRepository<PriceCalculation> _priceCalculation;
    private readonly IUnitOfWork _unitOfWork;
    public PricingParameterService(IGenericRepository<PricingParameter> pricingParameter, IGenericRepository<PriceCalculation> priceCalculation, IUnitOfWork unitOfWork)
    {
        _pricingParameter = pricingParameter;
        _priceCalculation = priceCalculation;
        _unitOfWork = unitOfWork;
    }
    public async Task<PricingParameterDto?> GetByIdAsync(Guid id)
    {
        var entity = await _pricingParameter.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<PricingParameterDto>> GetAllAsync(TransportType? transportType = null, TransportScope? transportScope = null, bool? isActive = null)
    {
        if (transportType.HasValue && !Enum.IsDefined(transportType.Value)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportType);
        if (transportScope.HasValue && !Enum.IsDefined(transportScope.Value)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportScope);
        var rows = await _pricingParameter.GetAllAsync(x => (!transportType.HasValue || x.TransportType == transportType.Value) && (!transportScope.HasValue || x.TransportScope == transportScope.Value) && (!isActive.HasValue || x.IsActive == isActive.Value));
        var result = new List<PricingParameterDto>();
        foreach (var row in rows.OrderBy(x => x.ValidFrom))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<PricingParameterDto> AddAsync(CreatePricingParameterDto request)
    {
        ValidateRequest(request);
        var entity = new PricingParameter();
        var candidate = new PricingParameter
        {
            TransportType = request.TransportType,
            TransportScope = request.TransportScope,
            BaseAmount = request.BaseAmount,
            PricePerKm = request.PricePerKm,
            ValidFrom = request.ValidFrom,
            ValidUntil = request.ValidUntil,
            IsActive = request.IsActive,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.TransportType = candidate.TransportType;
        entity.TransportScope = candidate.TransportScope;
        entity.BaseAmount = candidate.BaseAmount;
        entity.PricePerKm = candidate.PricePerKm;
        entity.ValidFrom = candidate.ValidFrom;
        entity.ValidUntil = candidate.ValidUntil;
        entity.IsActive = candidate.IsActive;
        await _pricingParameter.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<PricingParameterDto?> UpdateAsync(Guid id, UpdatePricingParameterDto request)
    {
        ValidateRequest(request);
        var entity = await _pricingParameter.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new PricingParameter
        {
            TransportType = request.TransportType,
            TransportScope = request.TransportScope,
            BaseAmount = request.BaseAmount,
            PricePerKm = request.PricePerKm,
            ValidFrom = request.ValidFrom,
            ValidUntil = request.ValidUntil,
            IsActive = request.IsActive,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.TransportType = candidate.TransportType;
        entity.TransportScope = candidate.TransportScope;
        entity.BaseAmount = candidate.BaseAmount;
        entity.PricePerKm = candidate.PricePerKm;
        entity.ValidFrom = candidate.ValidFrom;
        entity.ValidUntil = candidate.ValidUntil;
        entity.IsActive = candidate.IsActive;
        _pricingParameter.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _pricingParameter.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _priceCalculation.AnyAsync(x => x.PricingParameterId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.PriceCalculation);
        _pricingParameter.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(PricingParameter x)
    {
        if (!Enum.IsDefined(x.TransportType)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportType);
        if (!Enum.IsDefined(x.TransportScope)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportScope);
        if (x.BaseAmount < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.BaseAmount);
        if (x.PricePerKm < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.PricePerKm);
        if (x.ValidFrom == default || (x.ValidUntil.HasValue && x.ValidUntil.Value <= x.ValidFrom)) throw new ValidationException(ApiMessageKeys.InvalidValidityInterval);
        if (await _pricingParameter.AnyAsync(y => y.Id != x.Id && y.TransportType == x.TransportType && y.TransportScope == x.TransportScope && y.ValidFrom == x.ValidFrom)) throw new ConflictException(ApiMessageKeys.DuplicateValidityStart);
        if (x.IsActive && await _pricingParameter.AnyAsync(y => y.Id != x.Id && y.TransportType == x.TransportType && y.TransportScope == x.TransportScope && y.IsActive && (!x.ValidUntil.HasValue || y.ValidFrom < x.ValidUntil.Value) && (!y.ValidUntil.HasValue || x.ValidFrom < y.ValidUntil.Value))) throw new ConflictException(ApiMessageKeys.OverlappingPricingIntervals);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<PricingParameterDto> MapAsync(PricingParameter x)
    {
        return new PricingParameterDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            TransportType = x.TransportType,
            TransportScope = x.TransportScope,
            BaseAmount = x.BaseAmount,
            PricePerKm = x.PricePerKm,
            ValidFrom = x.ValidFrom,
            ValidUntil = x.ValidUntil,
            IsActive = x.IsActive,
        };
    }
    public async Task<PagedResult<PricingParameterDto>> GetPagedAsync(
    PricingParameterListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.TransportType.HasValue &&
            !Enum.IsDefined(request.TransportType.Value))
        {
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportType);
        }

        if (request.TransportScope.HasValue &&
            !Enum.IsDefined(request.TransportScope.Value))
        {
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.TransportScope);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            throw new ValidationException(
                ApiMessageKeys.PricingSearchNotSupported);
        }

        var descending = request.SortDescending;

        Func<IQueryable<PricingParameter>,
            IOrderedQueryable<PricingParameter>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "transporttype" => q => descending
                    ? q.OrderByDescending(x => x.TransportType)
                    : q.OrderBy(x => x.TransportType),

                "transportscope" => q => descending
                    ? q.OrderByDescending(x => x.TransportScope)
                    : q.OrderBy(x => x.TransportScope),

                "baseamount" => q => descending
                    ? q.OrderByDescending(x => x.BaseAmount)
                    : q.OrderBy(x => x.BaseAmount),

                "priceperkm" => q => descending
                    ? q.OrderByDescending(x => x.PricePerKm)
                    : q.OrderBy(x => x.PricePerKm),

                "validfrom" => q => descending
                    ? q.OrderByDescending(x => x.ValidFrom)
                    : q.OrderBy(x => x.ValidFrom),

                "validuntil" => q => descending
                    ? q.OrderByDescending(x => x.ValidUntil)
                    : q.OrderBy(x => x.ValidUntil),

                "isactive" => q => descending
                    ? q.OrderByDescending(x => x.IsActive)
                    : q.OrderBy(x => x.IsActive),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _pricingParameter.GetPagedAsync(
            request,
            orderBy,
            x =>
                (!request.TransportType.HasValue ||
                 x.TransportType == request.TransportType.Value)
                &&
                (!request.TransportScope.HasValue ||
                 x.TransportScope == request.TransportScope.Value)
                &&
                (!request.IsActive.HasValue ||
                 x.IsActive == request.IsActive.Value),
            cancellationToken);

        return await result.MapItemsAsync(MapAsync);
    }
}
