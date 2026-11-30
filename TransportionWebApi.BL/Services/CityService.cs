using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.City;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class CityService : ICityService
    {
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IGenericRepository<Country> _countryRepository;
        private readonly IGenericRepository<PostalCode> _postalCodeRepository;
        private readonly IGenericRepository<CustomerAddress> _customerAddressRepository;
        private readonly IGenericRepository<CompanyAddress> _companyAddressRepository;
        private readonly IGenericRepository<TransportAddress> _transportAddressRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CityService(
            IGenericRepository<City> cityRepository,
            IGenericRepository<Country> countryRepository,
            IGenericRepository<PostalCode> postalCodeRepository,
            IGenericRepository<CustomerAddress> customerAddressRepository,
            IGenericRepository<CompanyAddress> companyAddressRepository,
            IGenericRepository<TransportAddress> transportAddressRepository,
            IUnitOfWork unitOfWork)
        {
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _postalCodeRepository = postalCodeRepository;
            _customerAddressRepository = customerAddressRepository;
            _companyAddressRepository = companyAddressRepository;
            _transportAddressRepository = transportAddressRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CityDto?> GetByIdAsync(Guid id)
        {
            var city = await _cityRepository.GetByIdAsync(id);

            if (city == null)
                return null;

            var country = await _countryRepository
                .GetByIdAsync(city.CountryId);

            return MapToDto(city, country);
        }

        public async Task<List<CityDto>> GetAllAsync(
            Guid? countryId = null)
        {
            List<City> cities;

            if (countryId.HasValue)
            {
                if (countryId.Value == Guid.Empty)
                {
                    throw new ValidationException(
                        "Invalid country id.");
                }

                await GetCountryAsync(countryId.Value);

                cities = await _cityRepository.GetAllAsync(
                    x => x.CountryId == countryId.Value);
            }
            else
            {
                cities = await _cityRepository.GetAllAsync();
            }

            if (cities.Count == 0)
                return new List<CityDto>();

            var countryIds = cities
                .Select(x => x.CountryId)
                .Distinct()
                .ToList();

            var countries = await _countryRepository
                .GetAllAsync(x => countryIds.Contains(x.Id));

            var countryDictionary = countries.ToDictionary(
                x => x.Id);

            return cities
                .OrderBy(x => x.CityName)
                .Select(x => MapToDto(
                    x,
                    countryDictionary.GetValueOrDefault(
                        x.CountryId)))
                .ToList();
        }

        public async Task<CityDto> AddAsync(
            CreateCityDto request)
        {
            var cityName = ValidateCity(
                request.CityName,
                request.CountryId);

            var country = await GetCountryAsync(
                request.CountryId);

            var city = new City
            {
                CityName = cityName,
                CountryId = request.CountryId,
                CreatedDate = DateTime.UtcNow
            };

            await _cityRepository.AddAsync(city);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(city, country);
        }

        public async Task<CityDto?> UpdateAsync(
            Guid id,
            UpdateCityDto request)
        {
            var city = await _cityRepository.GetByIdAsync(id);

            if (city == null)
                return null;

            var cityName = ValidateCity(
                request.CityName,
                request.CountryId);

            var country = await GetCountryAsync(
                request.CountryId);

            if (city.CountryId != request.CountryId)
            {
                await ValidateDependenciesAsync(
                    id,
                    "The city's country cannot be changed");
            }

            city.CityName = cityName;
            city.CountryId = request.CountryId;

            _cityRepository.Update(city);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(city, country);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var city = await _cityRepository.GetByIdAsync(id);

            if (city == null)
                return false;

            await ValidateDependenciesAsync(
                id,
                "The city cannot be deleted");

            _cityRepository.Delete(city);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<Country> GetCountryAsync(
            Guid countryId)
        {
            var country = await _countryRepository
                .GetByIdAsync(countryId);

            if (country == null)
            {
                throw new NotFoundException(
                    "Country not found.");
            }

            return country;
        }

        private async Task ValidateDependenciesAsync(
            Guid cityId,
            string message)
        {
            var hasPostalCodes =
                await _postalCodeRepository.AnyAsync(
                    x => x.CityId == cityId);

            if (hasPostalCodes)
            {
                throw new ConflictException(
                    $"{message} because it has associated postal codes.");
            }

            var hasCustomerAddresses =
                await _customerAddressRepository.AnyAsync(
                    x => x.CityId == cityId);

            if (hasCustomerAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated customer addresses.");
            }

            var hasCompanyAddresses =
                await _companyAddressRepository.AnyAsync(
                    x => x.CityId == cityId);

            if (hasCompanyAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated company addresses.");
            }

            var hasTransportAddresses =
                await _transportAddressRepository.AnyAsync(
                    x => x.CityId == cityId);

            if (hasTransportAddresses)
            {
                throw new ConflictException(
                    $"{message} because it has associated transport addresses.");
            }
        }

        private static string ValidateCity(
            string? cityName,
            Guid countryId)
        {
            var errors = new List<string>();

            cityName = cityName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cityName))
            {
                errors.Add("City name is required.");
            }
            else if (cityName.Length > 150)
            {
                errors.Add(
                    "City name cannot exceed 150 characters.");
            }

            if (countryId == Guid.Empty)
            {
                errors.Add("Country is required.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            return cityName;
        }

        private static CityDto MapToDto(
            City city,
            Country? country)
        {
            return new CityDto
            {
                Id = city.Id,
                CityName = city.CityName,
                CountryId = city.CountryId,
                CountryName = country?.CountryName ?? string.Empty,
                CountryCode = country?.CountryCode ?? string.Empty,
                CreatedDate = city.CreatedDate,
                CreatedBy = city.CreatedBy,
                UpdatedDate = city.UpdatedDate,
                UpdatedBy = city.UpdatedBy
            };
        }
    }
}