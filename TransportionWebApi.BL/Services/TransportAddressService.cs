using System.Linq.Expressions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportAddress;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services;

public class TransportAddressService(IGenericRepository<TransportAddress> transportAddressRepo, IGenericRepository<Transport> transportRepo, IGenericRepository<Country> countryRepo, IGenericRepository<City> cityRepo, IGenericRepository<PostalCode> postalCodeRepo, IUnitOfWork unitOfWork) : ITransportAddressService
{
    private async Task<Transport> Parent(Guid id, bool edit = false)
    {
        var t = await transportRepo.GetByIdAsync(id) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
        if (edit && t.Status is TransportStatus.Completed or TransportStatus.Cancelled)
            throw new ConflictException(ApiMessageKeys.TransportClosed);
        return t;
    }
    private async Task Validate(TransportAddress x)
    {
        if (!Enum.IsDefined(x.AddressRole) || !Enum.IsDefined(x.AddressType)) throw new ValidationException(ApiMessageKeys.InvalidAddressTypeOrRole);
        var country = await countryRepo.GetByIdAsync(x.CountryId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);
        var city = await cityRepo.GetByIdAsync(x.CityId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);
        var postal = await postalCodeRepo.GetByIdAsync(x.PostalCodeId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);
        if (city.CountryId != country.Id || postal.CityId != city.Id) throw new ValidationException(ApiMessageKeys.InconsistentLocation);
        if (string.IsNullOrWhiteSpace(x.Street) || x.Street.Length > 250 || string.IsNullOrWhiteSpace(x.HouseNumber) || x.HouseNumber.Length > 30 || x.AddressDetail?.Length > 500) throw new ValidationException(ApiMessageKeys.InvalidAddressText);
        if (x.Latitude.HasValue != x.Longitude.HasValue || x.Latitude is < -90 or > 90 || x.Longitude is < -180 or > 180) throw new ValidationException(ApiMessageKeys.InvalidCoordinates);
        if (x.WalkingDistance is < 0 or > 99999999999999m) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.WalkingDistance);
        if (x.HasElevator == false && x.IsElevatorSuitable == true) throw new ValidationException(ApiMessageKeys.ElevatorUnavailable);
        if (x.StreetClosurePermitBy.HasValue && (!Enum.IsDefined(x.StreetClosurePermitBy.Value) || x.RequiresStreetClosure != true)) throw new ValidationException(ApiMessageKeys.InvalidPermitResponsibility);
    }
    public async Task<TransportAddressDto?> GetByIdAsync(Guid id)
    {
        var x = await transportAddressRepo.GetByIdAsync(id);
        return x == null ? null : await Map(x);
    }
    public async Task<List<TransportAddressDto>> GetAllAsync(Guid transportId)
    {
        await Parent(transportId);
        var result = new List<TransportAddressDto>();
        foreach (var x in await transportAddressRepo.GetAllAsync(x => x.TransportId == transportId)) result.Add(await Map(x));
        return result;
    }
    public async Task<TransportAddressDto> AddAsync(CreateTransportAddressDto request)
    {
        await Parent(request.TransportId, true);
        if (await transportAddressRepo.AnyAsync(x => x.TransportId == request.TransportId && x.AddressRole == request.AddressRole)) throw new ConflictException(ApiMessageKeys.AddressRoleExists);
        var x = new TransportAddress
        {
            TransportId = request.TransportId,
            AddressRole = request.AddressRole,
            AddressType = request.AddressType,
            CountryId = request.CountryId,
            CityId = request.CityId,
            PostalCodeId = request.PostalCodeId,
            Street = request.Street,
            HouseNumber = request.HouseNumber,
            AddressDetail = request.AddressDetail,
            FloorNumber = request.FloorNumber,
            HasElevator = request.HasElevator,
            IsElevatorSuitable = request.IsElevatorSuitable,
            RequiresExternalLift = request.RequiresExternalLift,
            HasParkingArea = request.HasParkingArea,
            WalkingDistance = request.WalkingDistance,
            RequiresParkingPermit = request.RequiresParkingPermit,
            RequiresStreetClosure = request.RequiresStreetClosure,
            StreetClosurePermitBy = request.StreetClosurePermitBy,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
        };
        await Validate(x);
        await transportAddressRepo.AddAsync(x);

        await ResetDistancesAsync(
            x.TransportId,
            x.AddressRole);

        await unitOfWork.SaveChangesAsync();

        return await Map(x);
    }
    public async Task<TransportAddressDto?> UpdateAsync(Guid id, UpdateTransportAddressDto request)
    {
        var x = await transportAddressRepo.GetByIdAsync(id);
        if (x == null) return null;
        await Parent(x.TransportId, true);
        var isLocationChanged =
    x.CountryId != request.CountryId ||
    x.CityId != request.CityId ||
    x.PostalCodeId != request.PostalCodeId ||
    x.Street != request.Street ||
    x.HouseNumber != request.HouseNumber ||
    x.Latitude != request.Latitude ||
    x.Longitude != request.Longitude;
        x.AddressType = request.AddressType;
        x.CountryId = request.CountryId;
        x.CityId = request.CityId;
        x.PostalCodeId = request.PostalCodeId;
        x.Street = request.Street;
        x.HouseNumber = request.HouseNumber;
        x.AddressDetail = request.AddressDetail;
        x.FloorNumber = request.FloorNumber;
        x.HasElevator = request.HasElevator;
        x.IsElevatorSuitable = request.IsElevatorSuitable;
        x.RequiresExternalLift = request.RequiresExternalLift;
        x.HasParkingArea = request.HasParkingArea;
        x.WalkingDistance = request.WalkingDistance;
        x.RequiresParkingPermit = request.RequiresParkingPermit;
        x.RequiresStreetClosure = request.RequiresStreetClosure;
        x.StreetClosurePermitBy = request.StreetClosurePermitBy;
        x.Latitude = request.Latitude;
        x.Longitude = request.Longitude;
        await Validate(x);

        transportAddressRepo.Update(x);

        if (isLocationChanged)
        {
            await ResetDistancesAsync(
                x.TransportId,
                x.AddressRole);
        }

        await unitOfWork.SaveChangesAsync();

        return await Map(x);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var x = await transportAddressRepo.GetByIdAsync(id);

        if (x == null)
            return false;

        await Parent(x.TransportId, true);

        transportAddressRepo.Delete(x);

        await ResetDistancesAsync(
            x.TransportId,
            x.AddressRole);

        await unitOfWork.SaveChangesAsync();

        return true;
    }
    private async Task<TransportAddressDto> Map(TransportAddress x)
    {
        var country = await countryRepo.GetByIdAsync(x.CountryId);
        var city = await cityRepo.GetByIdAsync(x.CityId);
        var postal = await postalCodeRepo.GetByIdAsync(x.PostalCodeId);
        return new TransportAddressDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            TransportId = x.TransportId,
            AddressRole = x.AddressRole,
            AddressType = x.AddressType,
            CountryId = x.CountryId,
            CityId = x.CityId,
            PostalCodeId = x.PostalCodeId,
            Street = x.Street,
            HouseNumber = x.HouseNumber,
            AddressDetail = x.AddressDetail,
            FloorNumber = x.FloorNumber,
            HasElevator = x.HasElevator,
            IsElevatorSuitable = x.IsElevatorSuitable,
            RequiresExternalLift = x.RequiresExternalLift,
            HasParkingArea = x.HasParkingArea,
            WalkingDistance = x.WalkingDistance,
            RequiresParkingPermit = x.RequiresParkingPermit,
            RequiresStreetClosure = x.RequiresStreetClosure,
            StreetClosurePermitBy = x.StreetClosurePermitBy,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            CountryName = country?.CountryName ?? string.Empty,
            CountryCode = country?.CountryCode ?? string.Empty,
            CityName = city?.CityName ?? string.Empty,
            PostalCode = postal?.Code ?? string.Empty,
        };
    }
    private async Task ResetDistancesAsync(
     Guid transportId,
     AddressRole addressRole)
    {
        var transport =
            await transportRepo.GetByIdAsync(transportId);

        if (transport == null)
            return;

        if (addressRole == AddressRole.Pickup)
        {
            transport.CompanyPickupDistanceKm = null;
            transport.PickupDeliveryDistanceKm = null;
        }
        else if (addressRole == AddressRole.Delivery)
        {
            transport.PickupDeliveryDistanceKm = null;
        }

        transportRepo.Update(transport);
    }
    public async Task<PagedResult<TransportAddressDto>> GetPagedAsync(
    TransportAddressListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.TransportId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);

        await Parent(request.TransportId);

        var search = request.Search?.Trim();
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<TransportAddress> Sort<TKey>(
            IQueryable<TransportAddress> query,
            Expression<Func<TransportAddress, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await transportAddressRepo.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "addressrole" => Sort(query, x => x.AddressRole),
                "addresstype" => Sort(query, x => x.AddressType),
                "street" => Sort(query, x => x.Street),
                "floornumber" => Sort(query, x => x.FloorNumber),
                "walkingdistance" => Sort(query, x => x.WalkingDistance),
                null or "" or "createddate" => Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x => x.TransportId == request.TransportId
                && (!request.AddressRole.HasValue ||
                    x.AddressRole == request.AddressRole.Value)
                && (!request.AddressType.HasValue ||
                    x.AddressType == request.AddressType.Value)
                && (string.IsNullOrEmpty(search) ||
                    x.Street.Contains(search) ||
                    x.HouseNumber.Contains(search) ||
                    (x.AddressDetail != null &&
                     x.AddressDetail.Contains(search))),
            cancellationToken);

        return await result.MapItemsAsync(Map);
    }
}
