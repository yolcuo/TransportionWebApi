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
using TransportionWebApi.Entities.DTOs.CustomerAddress;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class CustomerAddressService : ICustomerAddressService
{
    private readonly IGenericRepository<CustomerAddress> _customerAddress;
    private readonly IGenericRepository<Customer> _customer;
    private readonly IGenericRepository<Country> _country;
    private readonly IGenericRepository<City> _city;
    private readonly IGenericRepository<PostalCode> _postalCode;
    private readonly IUnitOfWork _unitOfWork;
    public CustomerAddressService(IGenericRepository<CustomerAddress> customerAddress, IGenericRepository<Customer> customer, IGenericRepository<Country> country, IGenericRepository<City> city, IGenericRepository<PostalCode> postalCode, IUnitOfWork unitOfWork)
    {
        _customerAddress = customerAddress;
        _customer = customer;
        _country = country;
        _city = city;
        _postalCode = postalCode;
        _unitOfWork = unitOfWork;
    }
    public async Task<CustomerAddressDto?> GetByIdAsync(Guid id)
    {
        var entity = await _customerAddress.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<CustomerAddressDto>> GetAllAsync(Guid? customerId = null)
    {
        if (customerId == Guid.Empty) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CustomerId);
        var rows = await _customerAddress.GetAllAsync(x => (!customerId.HasValue || x.CustomerId == customerId.Value));
        var result = new List<CustomerAddressDto>();
        foreach (var row in rows.OrderBy(x => x.AddressTitle))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<CustomerAddressDto> AddAsync(CreateCustomerAddressDto request)
    {
        ValidateRequest(request);
        var entity = new CustomerAddress();
        var candidate = new CustomerAddress
        {
            CustomerId = request.CustomerId,
            AddressTitle = request.AddressTitle.Trim(),
            AddressType = request.AddressType,
            CountryId = request.CountryId,
            CityId = request.CityId,
            PostalCodeId = request.PostalCodeId,
            Street = request.Street.Trim(),
            HouseNumber = request.HouseNumber.Trim(),
            FloorNumber = request.FloorNumber,
            AddressDetail = Normalize(request.AddressDetail),
            IsDefault = request.IsDefault,
            IsBillingAddress = request.IsBillingAddress,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            if (candidate.IsDefault)
            {
                var defaults = await _customerAddress.GetAllAsync(x => x.CustomerId == candidate.CustomerId && x.Id != candidate.Id && x.IsDefault);
                foreach (var old in defaults) { old.IsDefault = false; _customerAddress.Update(old); }
                await _unitOfWork.SaveChangesAsync();
            }
            entity.CustomerId = candidate.CustomerId;
            entity.AddressTitle = candidate.AddressTitle;
            entity.AddressType = candidate.AddressType;
            entity.CountryId = candidate.CountryId;
            entity.CityId = candidate.CityId;
            entity.PostalCodeId = candidate.PostalCodeId;
            entity.Street = candidate.Street;
            entity.HouseNumber = candidate.HouseNumber;
            entity.FloorNumber = candidate.FloorNumber;
            entity.AddressDetail = candidate.AddressDetail;
            entity.IsDefault = candidate.IsDefault;
            entity.IsBillingAddress = candidate.IsBillingAddress;
            await _customerAddress.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch { await _unitOfWork.RollbackTransactionAsync(); throw; }
        return await MapAsync(entity);
    }
    public async Task<CustomerAddressDto?> UpdateAsync(Guid id, UpdateCustomerAddressDto request)
    {
        ValidateRequest(request);
        var entity = await _customerAddress.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new CustomerAddress
        {
            AddressTitle = request.AddressTitle.Trim(),
            AddressType = request.AddressType,
            CountryId = request.CountryId,
            CityId = request.CityId,
            PostalCodeId = request.PostalCodeId,
            Street = request.Street.Trim(),
            HouseNumber = request.HouseNumber.Trim(),
            FloorNumber = request.FloorNumber,
            AddressDetail = Normalize(request.AddressDetail),
            IsDefault = request.IsDefault,
            IsBillingAddress = request.IsBillingAddress,
        };
        candidate.CustomerId = entity.CustomerId;
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            if (candidate.IsDefault)
            {
                var defaults = await _customerAddress.GetAllAsync(x => x.CustomerId == candidate.CustomerId && x.Id != candidate.Id && x.IsDefault);
                foreach (var old in defaults) { old.IsDefault = false; _customerAddress.Update(old); }
                await _unitOfWork.SaveChangesAsync();
            }
            entity.AddressTitle = candidate.AddressTitle;
            entity.AddressType = candidate.AddressType;
            entity.CountryId = candidate.CountryId;
            entity.CityId = candidate.CityId;
            entity.PostalCodeId = candidate.PostalCodeId;
            entity.Street = candidate.Street;
            entity.HouseNumber = candidate.HouseNumber;
            entity.FloorNumber = candidate.FloorNumber;
            entity.AddressDetail = candidate.AddressDetail;
            entity.IsDefault = candidate.IsDefault;
            entity.IsBillingAddress = candidate.IsBillingAddress;
            _customerAddress.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch { await _unitOfWork.RollbackTransactionAsync(); throw; }
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _customerAddress.GetByIdAsync(id);
        if (entity == null) return false;
        _customerAddress.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(CustomerAddress x)
    {
        if (x.CustomerId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CustomerId);
        if (!Enum.IsDefined(x.AddressType)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.AddressType);
        if (x.CountryId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CountryId);
        if (x.CityId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.CityId);
        if (x.PostalCodeId == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.PostalCodeId);
        if (await _customer.GetByIdAsync(x.CustomerId) == null) throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Customer);
        var country = await _country.GetByIdAsync(x.CountryId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);
        var city = await _city.GetByIdAsync(x.CityId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);
        var postal = await _postalCode.GetByIdAsync(x.PostalCodeId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);
        if (city.CountryId != country.Id || postal.CityId != city.Id) throw new ValidationException(ApiMessageKeys.InconsistentLocation);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<CustomerAddressDto> MapAsync(CustomerAddress x)
    {
        var country = await _country.GetByIdAsync(x.CountryId);
        var city = await _city.GetByIdAsync(x.CityId);
        var postalCode = await _postalCode.GetByIdAsync(x.PostalCodeId);
        var customer = await _customer.GetByIdAsync(x.CustomerId);

        return new CustomerAddressDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            CustomerId = x.CustomerId,
            AddressTitle = x.AddressTitle,
            AddressType = x.AddressType,
            CountryId = x.CountryId,
            CityId = x.CityId,
            PostalCodeId = x.PostalCodeId,
            Street = x.Street,
            HouseNumber = x.HouseNumber,
            FloorNumber = x.FloorNumber,
            AddressDetail = x.AddressDetail,
            IsDefault = x.IsDefault,
            IsBillingAddress = x.IsBillingAddress,
            PostalCode = postalCode?.Code ?? string.Empty,
            CountryName = country?.CountryName ?? string.Empty,
            CountryCode = country?.CountryCode ?? string.Empty,
            CityName = city?.CityName ?? string.Empty,
            CustomerDisplayName = customer == null
                ? string.Empty
                : customer.CustomerType == CustomerType.Corporate
                    ? customer.CompanyName ?? string.Empty
                    : $"{customer.FirstName} {customer.LastName}".Trim(),
        };
    }
    public async Task<PagedResult<CustomerAddressDto>> GetPagedAsync(
    CustomerAddressListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.CustomerId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CustomerId);

        var search = Normalize(request.Search);
        var descending = request.SortDescending;

        Func<IQueryable<CustomerAddress>,
            IOrderedQueryable<CustomerAddress>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "addresstitle" => q => descending
                    ? q.OrderByDescending(x => x.AddressTitle)
                    : q.OrderBy(x => x.AddressTitle),

                "street" => q => descending
                    ? q.OrderByDescending(x => x.Street)
                    : q.OrderBy(x => x.Street),

                "addresstype" => q => descending
                    ? q.OrderByDescending(x => x.AddressType)
                    : q.OrderBy(x => x.AddressType),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _customerAddress.GetPagedAsync(
            request,
            orderBy,
            x =>
                (!request.CustomerId.HasValue ||
                 x.CustomerId == request.CustomerId.Value)
                &&
                (!request.IsDefault.HasValue ||
                 x.IsDefault == request.IsDefault.Value)
                &&
                (!request.IsBillingAddress.HasValue ||
                 x.IsBillingAddress == request.IsBillingAddress.Value)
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
