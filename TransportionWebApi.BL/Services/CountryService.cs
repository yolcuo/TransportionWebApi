using System.Globalization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Country;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class CountryService : ICountryService
    {
        private readonly IGenericRepository<Country> _countryRepository;
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IGenericRepository<CustomerAddress> _customerAddressRepository;
        private readonly IGenericRepository<CompanyAddress> _companyAddressRepository;
        private readonly IGenericRepository<TransportAddress> _transportAddressRepository;
        private readonly IUnitOfWork _unitOfWork;

        private static readonly HashSet<string> ValidCountryCodes =
            GetValidCountryCodes();

        public CountryService(
            IGenericRepository<Country> countryRepository,
            IGenericRepository<City> cityRepository,
            IGenericRepository<CustomerAddress> customerAddressRepository,
            IGenericRepository<CompanyAddress> companyAddressRepository,
            IGenericRepository<TransportAddress> transportAddressRepository,
            IUnitOfWork unitOfWork)
        {
            _countryRepository = countryRepository;
            _cityRepository = cityRepository;
            _customerAddressRepository = customerAddressRepository;
            _companyAddressRepository = companyAddressRepository;
            _transportAddressRepository = transportAddressRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CountryDto?> GetByIdAsync(Guid id)
        {
            var country = await _countryRepository.GetByIdAsync(id);

            if (country == null)
                return null;

            return MapToDto(country);
        }

        public async Task<List<CountryDto>> GetAllAsync()
        {
            var countries = await _countryRepository.GetAllAsync();

            return countries
                .OrderBy(x => x.CountryName)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<CountryDto> AddAsync(
            CreateCountryDto request)
        {
            var (countryName, countryCode) = ValidateCountry(
                request.CountryName,
                request.CountryCode);

            var exists = await _countryRepository.AnyAsync(
                x => x.CountryCode == countryCode);

            if (exists)
            {
                throw new ConflictException(
                    "A country with the same code already exists.");
            }

            var country = new Country
            {
                CountryName = countryName,
                CountryCode = countryCode,
                CreatedDate = DateTime.UtcNow
            };

            await _countryRepository.AddAsync(country);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(country);
        }

        public async Task<CountryDto?> UpdateAsync(
            Guid id,
            UpdateCountryDto request)
        {
            var country = await _countryRepository.GetByIdAsync(id);

            if (country == null)
                return null;

            var (countryName, countryCode) = ValidateCountry(
                request.CountryName,
                request.CountryCode);

            var exists = await _countryRepository.AnyAsync(
                x => x.CountryCode == countryCode && x.Id != id);

            if (exists)
            {
                throw new ConflictException(
                    "A country with the same code already exists.");
            }

            country.CountryName = countryName;
            country.CountryCode = countryCode;

            _countryRepository.Update(country);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(country);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var country = await _countryRepository.GetByIdAsync(id);

            if (country == null)
                return false;

            await ValidateDeleteAsync(id);

            _countryRepository.Delete(country);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ValidateDeleteAsync(Guid countryId)
        {
            var hasCities = await _cityRepository.AnyAsync(
                x => x.CountryId == countryId);

            if (hasCities)
            {
                throw new ConflictException(
                    "The country cannot be deleted because it has associated cities.");
            }

            var hasCustomerAddresses =
                await _customerAddressRepository.AnyAsync(
                    x => x.CountryId == countryId);

            if (hasCustomerAddresses)
            {
                throw new ConflictException(
                    "The country cannot be deleted because it has associated customer addresses.");
            }

            var hasCompanyAddresses =
                await _companyAddressRepository.AnyAsync(
                    x => x.CountryId == countryId);

            if (hasCompanyAddresses)
            {
                throw new ConflictException(
                    "The country cannot be deleted because it has associated company addresses.");
            }

            var hasTransportAddresses =
                await _transportAddressRepository.AnyAsync(
                    x => x.CountryId == countryId);

            if (hasTransportAddresses)
            {
                throw new ConflictException(
                    "The country cannot be deleted because it has associated transport addresses.");
            }
        }

        private static (string CountryName, string CountryCode)
            ValidateCountry(
                string? countryName,
                string? countryCode)
        {
            var errors = new List<string>();

            countryName = countryName?.Trim() ?? string.Empty;

            countryCode = countryCode?
                .Trim()
                .ToUpperInvariant() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(countryName))
            {
                errors.Add("Country name is required.");
            }
            else if (countryName.Length > 100)
            {
                errors.Add(
                    "Country name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(countryCode))
            {
                errors.Add("Country code is required.");
            }
            else if (countryCode.Length != 2 ||
                     !countryCode.All(c => c >= 'A' && c <= 'Z'))
            {
                errors.Add(
                    "Country code must consist of two letters.");
            }
            else if (!ValidCountryCodes.Contains(countryCode))
            {
                errors.Add("Invalid country code.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            return (countryName, countryCode);
        }

        private static HashSet<string> GetValidCountryCodes()
        {
            var countryCodes = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var cultures = CultureInfo.GetCultures(
                CultureTypes.SpecificCultures);

            foreach (var culture in cultures)
            {
                try
                {
                    var region = new RegionInfo(culture.Name);

                    var code = region.TwoLetterISORegionName;

                    if (code.Length == 2 &&
                        code.All(c => c >= 'A' && c <= 'Z'))
                    {
                        countryCodes.Add(code);
                    }
                }
                catch (ArgumentException)
                {
                    // Skip cultures without valid region information.
                }
            }

            return countryCodes;
        }

        private static CountryDto MapToDto(Country country)
        {
            return new CountryDto
            {
                Id = country.Id,
                CountryName = country.CountryName,
                CountryCode = country.CountryCode,
                CreatedDate = country.CreatedDate,
                CreatedBy = country.CreatedBy,
                UpdatedDate = country.UpdatedDate,
                UpdatedBy = country.UpdatedBy
            };
        }

        public async Task<PagedResult<CountryDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default)
        {
            var search = request.Search?.Trim();
            var descending = request.SortDescending;

            Func<IQueryable<Country>,
                IOrderedQueryable<Country>> orderBy =
                request.SortBy?.Trim().ToLowerInvariant() switch
                {
                    "countryname" => q => descending
                        ? q.OrderByDescending(x => x.CountryName)
                        : q.OrderBy(x => x.CountryName),

                    "countrycode" => q => descending
                        ? q.OrderByDescending(x => x.CountryCode)
                        : q.OrderBy(x => x.CountryCode),

                    null or "" or "createddate" => q => descending
                        ? q.OrderByDescending(x => x.CreatedDate)
                        : q.OrderBy(x => x.CreatedDate),

                    _ => throw new ValidationException(
                        "Invalid country sorting field.")
                };

            var result = await _countryRepository.GetPagedAsync(
                request,
                orderBy,
                x => string.IsNullOrEmpty(search) ||
                     x.CountryName.Contains(search) ||
                     x.CountryCode.Contains(search),
                cancellationToken);

            return result.WithItems(
                result.Items.Select(MapToDto).ToList());
        }
    }
}