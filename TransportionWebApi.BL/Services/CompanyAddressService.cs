using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.CompanyAddress;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class CompanyAddressService : ICompanyAddressService
{
    private readonly IGenericRepository<CompanyAddress> _companyAddress;
    private readonly IGenericRepository<Company> _company;
    private readonly IGenericRepository<Country> _country;
    private readonly IGenericRepository<City> _city;
    private readonly IGenericRepository<PostalCode> _postalCode;
    private readonly IGenericRepository<TransportAssignment> _transportAssignment;
    private readonly IGenericRepository<PriceCalculation> _priceCalculation;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGenericRepository<Transport> _transport;
    public CompanyAddressService(
     IGenericRepository<CompanyAddress> companyAddress,
     IGenericRepository<Company> company,
     IGenericRepository<Country> country,
     IGenericRepository<City> city,
     IGenericRepository<PostalCode> postalCode,
     IGenericRepository<TransportAssignment> transportAssignment,
     IGenericRepository<PriceCalculation> priceCalculation,
     IGenericRepository<Transport> transport,
     IUnitOfWork unitOfWork)
    {
        _companyAddress = companyAddress;
        _company = company;
        _country = country;
        _city = city;
        _postalCode = postalCode;
        _transportAssignment = transportAssignment;
        _priceCalculation = priceCalculation;
        _transport = transport;
        _unitOfWork = unitOfWork;
    }
    public async Task<CompanyAddressDto?> GetByIdAsync(Guid id)
    {
        var entity = await _companyAddress.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<CompanyAddressDto>> GetAllAsync(Guid? companyId = null)
    {
        if (companyId == Guid.Empty) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CompanyId);
        var rows = await _companyAddress.GetAllAsync(x => (!companyId.HasValue || x.CompanyId == companyId.Value));
        var result = new List<CompanyAddressDto>();
        foreach (var row in rows.OrderBy(x => x.AddressTitle))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<CompanyAddressDto> AddAsync(CreateCompanyAddressDto request)
    {
        ValidateRequest(request);
        var entity = new CompanyAddress();
        var candidate = new CompanyAddress
        {
            CompanyId = request.CompanyId,
            AddressTitle = request.AddressTitle.Trim(),
            CountryId = request.CountryId,
            CityId = request.CityId,
            PostalCodeId = request.PostalCodeId,
            Street = request.Street.Trim(),
            HouseNumber = request.HouseNumber.Trim(),
            AddressDetail = Normalize(request.AddressDetail),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.CompanyId = candidate.CompanyId;
        entity.AddressTitle = candidate.AddressTitle;
        entity.CountryId = candidate.CountryId;
        entity.CityId = candidate.CityId;
        entity.PostalCodeId = candidate.PostalCodeId;
        entity.Street = candidate.Street;
        entity.HouseNumber = candidate.HouseNumber;
        entity.AddressDetail = candidate.AddressDetail;
        entity.Latitude = candidate.Latitude;
        entity.Longitude = candidate.Longitude;
        await _companyAddress.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<CompanyAddressDto?> UpdateAsync(Guid id, UpdateCompanyAddressDto request)
    {
        ValidateRequest(request);
        var entity = await _companyAddress.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new CompanyAddress
        {
            AddressTitle = request.AddressTitle.Trim(),
            CountryId = request.CountryId,
            CityId = request.CityId,
            PostalCodeId = request.PostalCodeId,
            Street = request.Street.Trim(),
            HouseNumber = request.HouseNumber.Trim(),
            AddressDetail = Normalize(request.AddressDetail),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
        };
        candidate.CompanyId = entity.CompanyId;
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        var isLocationChanged =
    entity.CountryId != candidate.CountryId ||
    entity.CityId != candidate.CityId ||
    entity.PostalCodeId != candidate.PostalCodeId ||
    entity.Street != candidate.Street ||
    entity.HouseNumber != candidate.HouseNumber ||
    entity.Latitude != candidate.Latitude ||
    entity.Longitude != candidate.Longitude;
        entity.AddressTitle = candidate.AddressTitle;
        entity.CountryId = candidate.CountryId;
        entity.CityId = candidate.CityId;
        entity.PostalCodeId = candidate.PostalCodeId;
        entity.Street = candidate.Street;
        entity.HouseNumber = candidate.HouseNumber;
        entity.AddressDetail = candidate.AddressDetail;
        entity.Latitude = candidate.Latitude;
        entity.Longitude = candidate.Longitude;
        _companyAddress.Update(entity);

        if (isLocationChanged)
        {
            await ResetTransportDistancesAsync(entity.Id);
        }

        await _unitOfWork.SaveChangesAsync();

        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _companyAddress.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _transportAssignment.AnyAsync(x => x.CompanyAddressId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.TransportAssignment);
        if (await _priceCalculation.AnyAsync(x => x.CompanyAddressId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.PriceCalculation);
        _companyAddress.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(CompanyAddress x)
    {
        if (x.CompanyId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CompanyId);
        if (x.CountryId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CountryId);
        if (x.CityId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CityId);
        if (x.PostalCodeId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.PostalCodeId);
        if (await _company.GetByIdAsync(x.CompanyId) == null) throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Company);
        var country = await _country.GetByIdAsync(x.CountryId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);
        var city = await _city.GetByIdAsync(x.CityId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);
        var postal = await _postalCode.GetByIdAsync(x.PostalCodeId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);
        if (city.CountryId != country.Id || postal.CityId != city.Id) throw new ValidationException(ApiMessageKeys.InconsistentLocation);
        if (x.Latitude.HasValue != x.Longitude.HasValue || x.Latitude < -90 || x.Latitude > 90 || x.Longitude < -180 || x.Longitude > 180) throw new ValidationException(ApiMessageKeys.InvalidCoordinates);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<CompanyAddressDto> MapAsync(CompanyAddress x)
    {
        var country = await _country.GetByIdAsync(x.CountryId);
        var city = await _city.GetByIdAsync(x.CityId);
        var postalCode = await _postalCode.GetByIdAsync(x.PostalCodeId);
        var company = await _company.GetByIdAsync(x.CompanyId);

        return new CompanyAddressDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            CompanyId = x.CompanyId,
            AddressTitle = x.AddressTitle,
            CountryId = x.CountryId,
            CityId = x.CityId,
            PostalCodeId = x.PostalCodeId,
            Street = x.Street,
            HouseNumber = x.HouseNumber,
            AddressDetail = x.AddressDetail,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            PostalCode = postalCode?.Code ?? string.Empty,
            CountryName = country?.CountryName ?? string.Empty,
            CountryCode = country?.CountryCode ?? string.Empty,
            CityName = city?.CityName ?? string.Empty,
            CompanyName = company?.Name ?? string.Empty,
        };
    }
    private async Task ResetTransportDistancesAsync(
    Guid companyAddressId)
    {
        var assignments =
            await _transportAssignment.GetAllAsync(
                x => x.CompanyAddressId == companyAddressId
                     && x.IsCurrent);

        var transportIds = assignments
            .Select(x => x.TransportId)
            .Distinct()
            .ToList();

        if (transportIds.Count == 0)
            return;

        var transports = await _transport.GetAllAsync(
            x => transportIds.Contains(x.Id)
                 && x.Status != TransportStatus.Completed
                 && x.Status != TransportStatus.Cancelled);

        foreach (var transport in transports)
        {
            transport.CompanyPickupDistanceKm = null;

            _transport.Update(transport);
        }
    }

    public async Task<PagedResult<CompanyAddressDto>> GetPagedAsync(
    CompanyAddressListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.CompanyId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CompanyId);

        var search = Normalize(request.Search);
        var descending = request.SortDescending;

        Func<IQueryable<CompanyAddress>,
            IOrderedQueryable<CompanyAddress>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "addresstitle" => q => descending
                    ? q.OrderByDescending(x => x.AddressTitle)
                    : q.OrderBy(x => x.AddressTitle),

                "street" => q => descending
                    ? q.OrderByDescending(x => x.Street)
                    : q.OrderBy(x => x.Street),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _companyAddress.GetPagedAsync(
            request,
            orderBy,
            x =>
                (!request.CompanyId.HasValue ||
                 x.CompanyId == request.CompanyId.Value)
                &&
                (search == null ||
                 x.AddressTitle.Contains(search) ||
                 x.Street.Contains(search) ||
                 x.HouseNumber.Contains(search) ||
                 (x.AddressDetail != null &&
                  x.AddressDetail.Contains(search))),
            cancellationToken);

        return await result.MapItemsAsync(MapAsync);
    }
}
