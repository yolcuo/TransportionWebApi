using System.Text.RegularExpressions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.PostalCode;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class PostalCodeService : IPostalCodeService
    {
        private readonly IGenericRepository<PostalCode> _postalCodeRepository;
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IGenericRepository<Country> _countryRepository;
        private readonly IGenericRepository<CustomerAddress> _customerAddressRepository;
        private readonly IGenericRepository<CompanyAddress> _companyAddressRepository;
        private readonly IGenericRepository<TransportAddress> _transportAddressRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PostalCodeService(
            IGenericRepository<PostalCode> postalCodeRepository,
            IGenericRepository<City> cityRepository,
            IGenericRepository<Country> countryRepository,
            IGenericRepository<CustomerAddress> customerAddressRepository,
            IGenericRepository<CompanyAddress> companyAddressRepository,
            IGenericRepository<TransportAddress> transportAddressRepository,
            IUnitOfWork unitOfWork)
        {
            _postalCodeRepository = postalCodeRepository;
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _customerAddressRepository = customerAddressRepository;
            _companyAddressRepository = companyAddressRepository;
            _transportAddressRepository = transportAddressRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PostalCodeDto?> GetByIdAsync(Guid id)
        {
            var postalCode = await _postalCodeRepository
                .GetByIdAsync(id);

            if (postalCode == null)
                return null;

            var (city, country) = await GetLocationAsync(
                postalCode.CityId);

            return MapToDto(postalCode, city, country);
        }

        public async Task<List<PostalCodeDto>> GetAllAsync(
            Guid? cityId = null)
        {
            if (cityId.HasValue)
            {
                if (cityId.Value == Guid.Empty)
                {
                    throw new ValidationException(
                        "Invalid city id.");
                }

                var (city, country) = await GetLocationAsync(
                    cityId.Value);

                var filteredPostalCodes =
                    await _postalCodeRepository.GetAllAsync(
                        x => x.CityId == cityId.Value);

                return filteredPostalCodes
                    .OrderBy(x => x.Code)
                    .Select(x => MapToDto(x, city, country))
                    .ToList();
            }

            var postalCodes =
                await _postalCodeRepository.GetAllAsync();

            if (postalCodes.Count == 0)
                return new List<PostalCodeDto>();

            var cityIds = postalCodes
                .Select(x => x.CityId)
                .Distinct()
                .ToList();

            var cities = await _cityRepository.GetAllAsync(
                x => cityIds.Contains(x.Id));

            var cityDictionary = cities.ToDictionary(
                x => x.Id);

            var countryIds = cities
                .Select(x => x.CountryId)
                .Distinct()
                .ToList();

            var countries = await _countryRepository.GetAllAsync(
                x => countryIds.Contains(x.Id));

            var countryDictionary = countries.ToDictionary(
                x => x.Id);

            return postalCodes
                .OrderBy(x => x.Code)
                .Select(x =>
                {
                    if (!cityDictionary.TryGetValue(
                        x.CityId, out var city))
                    {
                        throw new BusinessException(
                            "Postal code has an invalid city reference.");
                    }

                    if (!countryDictionary.TryGetValue(
                        city.CountryId, out var country))
                    {
                        throw new BusinessException(
                            "City has an invalid country reference.");
                    }

                    return MapToDto(x, city, country);
                })
                .ToList();
        }

        public async Task<PostalCodeDto> AddAsync(
            CreatePostalCodeDto request)
        {
            var code = ValidatePostalCode(
                request.Code,
                request.CityId);

            var (city, country) = await GetLocationAsync(
                request.CityId);

            ValidateCountryFormat(
                code,
                country.CountryCode);

            var exists = await _postalCodeRepository.AnyAsync(
                x => x.CityId == request.CityId &&
                     x.Code == code);

            if (exists)
            {
                throw new ConflictException(
                    "The postal code already exists for this city.");
            }

            var postalCode = new PostalCode
            {
                Code = code,
                CityId = request.CityId,
                CreatedDate = DateTime.UtcNow
            };

            await _postalCodeRepository.AddAsync(postalCode);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(postalCode, city, country);
        }

        public async Task<PostalCodeDto?> UpdateAsync(
            Guid id,
            UpdatePostalCodeDto request)
        {
            var postalCode = await _postalCodeRepository
                .GetByIdAsync(id);

            if (postalCode == null)
                return null;

            var code = ValidatePostalCode(
                request.Code,
                request.CityId);

            var (city, country) = await GetLocationAsync(
                request.CityId);

            ValidateCountryFormat(
                code,
                country.CountryCode);

            if (postalCode.CityId != request.CityId)
            {
                await ValidateDependenciesAsync(
                    id,
                    "The postal code's city cannot be changed");
            }

            var exists = await _postalCodeRepository.AnyAsync(
                x => x.CityId == request.CityId &&
                     x.Code == code &&
                     x.Id != id);

            if (exists)
            {
                throw new ConflictException(
                    "The postal code already exists for this city.");
            }

            postalCode.Code = code;
            postalCode.CityId = request.CityId;

            _postalCodeRepository.Update(postalCode);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(postalCode, city, country);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var postalCode = await _postalCodeRepository
                .GetByIdAsync(id);

            if (postalCode == null)
                return false;

            await ValidateDependenciesAsync(
                id,
                "The postal code cannot be deleted");

            _postalCodeRepository.Delete(postalCode);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<(City City, Country Country)>
            GetLocationAsync(Guid cityId)
        {
            var city = await _cityRepository
                .GetByIdAsync(cityId);

            if (city == null)
            {
                throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.City);
            }

            var country = await _countryRepository
                .GetByIdAsync(city.CountryId);

            if (country == null)
            {
                throw new NotFoundException(ApiMessageKeys.NotFound, ApiEntityKeys.Country);
            }

            return (city, country);
        }

        private async Task ValidateDependenciesAsync(
            Guid postalCodeId,
            string message)
        {
            var hasCustomerAddresses =
                await _customerAddressRepository.AnyAsync(
                    x => x.PostalCodeId == postalCodeId);

            if (hasCustomerAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated customer addresses.");
            }

            var hasCompanyAddresses =
                await _companyAddressRepository.AnyAsync(
                    x => x.PostalCodeId == postalCodeId);

            if (hasCompanyAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated company addresses.");
            }

            var hasTransportAddresses =
                await _transportAddressRepository.AnyAsync(
                    x => x.PostalCodeId == postalCodeId);

            if (hasTransportAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated transport addresses.");
            }
        }

        private static string ValidatePostalCode(
            string? code,
            Guid cityId)
        {
            var errors = new List<string>();

            code = code?
                .Trim()
                .ToUpperInvariant() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add("Postal code is required.");
            }
            else if (code.Length > 20)
            {
                errors.Add(
                    "Postal code cannot exceed 20 characters.");
            }

            if (cityId == Guid.Empty)
            {
                errors.Add("City is required.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            return code;
        }

        private static void ValidateCountryFormat(
            string code,
            string countryCode)
        {
            if (countryCode == "DE" &&
                !Regex.IsMatch(code, @"^[0-9]{5}$"))
            {
                throw new ValidationException(
                    "German postal codes must consist of exactly five digits.");
            }
        }

        private static PostalCodeDto MapToDto(
            PostalCode postalCode,
            City city,
            Country country)
        {
            return new PostalCodeDto
            {
                Id = postalCode.Id,
                Code = postalCode.Code,
                CityId = postalCode.CityId,
                CityName = city.CityName,
                CountryId = country.Id,
                CountryName = country.CountryName,
                CountryCode = country.CountryCode,
                CreatedDate = postalCode.CreatedDate,
                CreatedBy = postalCode.CreatedBy,
                UpdatedDate = postalCode.UpdatedDate,
                UpdatedBy = postalCode.UpdatedBy
            };
        }

        public async Task<PagedResult<PostalCodeDto>> GetPagedAsync(
    PostalCodeListRequest request,
    CancellationToken cancellationToken = default)
        {
            if (request.CityId == Guid.Empty)
            {
                throw new ValidationException(
                    "Invalid city id.");
            }

            if (request.CityId.HasValue)
            {
                await GetLocationAsync(request.CityId.Value);
            }

            var cityId = request.CityId;
            var search = request.Search?.Trim();
            var descending = request.SortDescending;

            Func<IQueryable<PostalCode>,
                IOrderedQueryable<PostalCode>> orderBy =
                request.SortBy?.Trim().ToLowerInvariant() switch
                {
                    "code" => q => descending
                        ? q.OrderByDescending(x => x.Code)
                        : q.OrderBy(x => x.Code),

                    null or "" or "createddate" => q => descending
                        ? q.OrderByDescending(x => x.CreatedDate)
                        : q.OrderBy(x => x.CreatedDate),

                    _ => throw new ValidationException(
                        "Invalid postal code sorting field.")
                };

            var result = await _postalCodeRepository.GetPagedAsync(
                request,
                orderBy,
                x =>
                    (!cityId.HasValue ||
                     x.CityId == cityId.Value)
                    &&
                    (string.IsNullOrEmpty(search) ||
                     x.Code.Contains(search)),
                cancellationToken);

            var cityIds = result.Items
                .Select(x => x.CityId)
                .Distinct()
                .ToList();

            var cities = await _cityRepository.GetAllAsync(
                x => cityIds.Contains(x.Id));

            var cityDictionary = cities.ToDictionary(
                x => x.Id);

            var countryIds = cities
                .Select(x => x.CountryId)
                .Distinct()
                .ToList();

            var countries = await _countryRepository.GetAllAsync(
                x => countryIds.Contains(x.Id));

            var countryDictionary = countries.ToDictionary(
                x => x.Id);

            var items = new List<PostalCodeDto>();

            foreach (var row in result.Items)
            {
                if (!cityDictionary.TryGetValue(
                    row.CityId, out var city))
                {
                    throw new BusinessException(
                        "Postal code has an invalid city reference.");
                }

                if (!countryDictionary.TryGetValue(
                    city.CountryId, out var country))
                {
                    throw new BusinessException(
                        "Postal code has an invalid country reference.");
                }

                items.Add(MapToDto(row, city, country));
            }

            return result.WithItems(items);
        }
    }
}