using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using TransportionWebApi.BL.Helpers;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Customer;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException =
    TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IGenericRepository<CustomerAddress> _customerAddressRepository;
        private readonly IGenericRepository<Transport> _transportRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(
            IGenericRepository<Customer> customerRepository,
            IGenericRepository<CustomerAddress> customerAddressRepository,
            IGenericRepository<Transport> transportRepository,
            IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _transportRepository = transportRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CustomerDto?> GetByIdAsync(Guid id)
        {
            var customer = await _customerRepository
                .GetByIdAsync(id);

            if (customer == null)
                return null;

            return MapToDto(customer);
        }

        public async Task<List<CustomerDto>> GetAllAsync(
            CustomerType? customerType = null,
            string? search = null)
        {
            if (customerType.HasValue &&
                !Enum.IsDefined(customerType.Value))
            {
                throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CustomerType);
            }

            search = NormalizeString(search);

            var customers = await _customerRepository.GetAllAsync(
                x =>
                    (!customerType.HasValue ||
                     x.CustomerType == customerType.Value)
                    &&
                    (
                        search == null ||

                        (x.FirstName != null &&
                         x.FirstName.Contains(search)) ||

                        (x.LastName != null &&
                         x.LastName.Contains(search)) ||

                        ((x.FirstName ?? "") + " " +
                         (x.LastName ?? "")).Contains(search) ||

                        (x.CompanyName != null &&
                         x.CompanyName.Contains(search)) ||

                        (x.GovernmentId != null &&
                         x.GovernmentId.Contains(search)) ||

                        (x.PassportNo != null &&
                         x.PassportNo.Contains(search)) ||

                        (x.TaxNo != null &&
                         x.TaxNo.Contains(search)) ||

                        (x.Telephone1 != null &&
                         x.Telephone1.Contains(search)) ||

                        (x.Telephone2 != null &&
                         x.Telephone2.Contains(search)) ||

                        (x.Mail1 != null &&
                         x.Mail1.Contains(search)) ||

                        (x.Mail2 != null &&
                         x.Mail2.Contains(search))
                    ));

            return customers
                .Select(MapToDto)
                .OrderBy(x => x.DisplayName)
                .ThenBy(x => x.Id)
                .ToList();
        }

        public async Task<CustomerDto> AddAsync(
            CreateCustomerDto request)
        {
            var customer = new Customer
            {
                CustomerType = request.CustomerType,
                FirstName = NormalizeString(request.FirstName),
                LastName = NormalizeString(request.LastName),
                GovernmentId = NormalizeString(request.GovernmentId),
                PassportNo = NormalizeString(request.PassportNo),
                TaxNo = NormalizeString(request.TaxNo),
                Gender = request.Gender,
                BirthDay = request.BirthDay?.Date,
                CompanyName = NormalizeString(request.CompanyName),
                TaxOffice = NormalizeString(request.TaxOffice),
                DialCode1 = NormalizeString(request.DialCode1),
                Telephone1 = NormalizeString(request.Telephone1),
                Mail1 = NormalizeString(request.Mail1),
                DialCode2 = NormalizeString(request.DialCode2),
                Telephone2 = NormalizeString(request.Telephone2),
                Mail2 = NormalizeString(request.Mail2),
                CreatedDate = DateTime.UtcNow
            };

            ValidateCustomer(customer);

            await _customerRepository.AddAsync(customer);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<CustomerDto?> UpdateAsync(
            Guid id,
            UpdateCustomerDto request)
        {
            var customer = await _customerRepository
                .GetByIdAsync(id);

            if (customer == null)
                return null;

            customer.CustomerType = request.CustomerType;
            customer.FirstName = NormalizeString(request.FirstName);
            customer.LastName = NormalizeString(request.LastName);
            customer.GovernmentId = NormalizeString(request.GovernmentId);
            customer.PassportNo = NormalizeString(request.PassportNo);
            customer.TaxNo = NormalizeString(request.TaxNo);
            customer.Gender = request.Gender;
            customer.BirthDay = request.BirthDay?.Date;
            customer.CompanyName = NormalizeString(request.CompanyName);
            customer.TaxOffice = NormalizeString(request.TaxOffice);
            customer.DialCode1 = NormalizeString(request.DialCode1);
            customer.Telephone1 = NormalizeString(request.Telephone1);
            customer.Mail1 = NormalizeString(request.Mail1);
            customer.DialCode2 = NormalizeString(request.DialCode2);
            customer.Telephone2 = NormalizeString(request.Telephone2);
            customer.Mail2 = NormalizeString(request.Mail2);

            ValidateCustomer(customer);

            _customerRepository.Update(customer);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await _customerRepository
                .GetByIdAsync(id);

            if (customer == null)
                return false;

            var hasAddresses =
                await _customerAddressRepository.AnyAsync(
                    x => x.CustomerId == id);

            if (hasAddresses)
            {
                throw new ConflictException(
                    ApiMessageKeys.CustomerHasAddresses);
            }

            var hasTransports =
                await _transportRepository.AnyAsync(
                    x => x.CustomerId == id);

            if (hasTransports)
            {
                throw new ConflictException(
                    ApiMessageKeys.CustomerHasTransports);
            }

            _customerRepository.Delete(customer);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static void ValidateCustomer(Customer customer)
        {
            var errors = new List<LocalizedValidationError>();

            if (!Enum.IsDefined(customer.CustomerType))
            {
                errors.Add(ApiValidationKeys.CustomerTypeInvalid);
            }

            if (customer.CustomerType == CustomerType.Individual)
            {
                if (string.IsNullOrWhiteSpace(customer.FirstName))
                {
                    errors.Add(
                        ApiMessageKeys.IndividualFirstNameRequired);
                }

                if (string.IsNullOrWhiteSpace(customer.LastName))
                {
                    errors.Add(
                        ApiMessageKeys.IndividualLastNameRequired);
                }
            }

            if (customer.CustomerType == CustomerType.Corporate)
            {
                if (string.IsNullOrWhiteSpace(customer.CompanyName))
                {
                    errors.Add(
                        ApiMessageKeys.CorporateCompanyNameRequired);
                }
            }

            if (customer.Gender.HasValue &&
                !Enum.IsDefined(customer.Gender.Value))
            {
                errors.Add(ApiValidationKeys.GenderInvalid);
            }

            if (customer.BirthDay.HasValue &&
                customer.BirthDay.Value.Date > DateTime.UtcNow.Date)
            {
                errors.Add(ApiMessageKeys.BirthDateFuture);
            }

            ValidateTelephone(
                customer.DialCode1,
                customer.Telephone1,
                "1",
                errors);

            ValidateTelephone(
                customer.DialCode2,
                customer.Telephone2,
                "2",
                errors);

            ValidateEmail(
                customer.Mail1,
                "Mail1",
                errors);

            ValidateEmail(
                customer.Mail2,
                "Mail2",
                errors);

            if (string.IsNullOrWhiteSpace(customer.Telephone1) &&
                string.IsNullOrWhiteSpace(customer.Telephone2) &&
                string.IsNullOrWhiteSpace(customer.Mail1) &&
                string.IsNullOrWhiteSpace(customer.Mail2))
            {
                errors.Add(
                    ApiMessageKeys.CustomerContactRequired);
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        private static void ValidateTelephone(
            string? dialCode,
            string? telephone,
            string fieldNumber,
            List<LocalizedValidationError> errors)
        {
            var hasDialCode =
                !string.IsNullOrWhiteSpace(dialCode);

            var hasTelephone =
                !string.IsNullOrWhiteSpace(telephone);

            if (hasTelephone && !hasDialCode)
            {
                errors.Add(
                    new LocalizedValidationError(ApiMessageKeys.DialCodeRequiredForTelephone, fieldNumber));
            }

            if (hasDialCode && !hasTelephone)
            {
                errors.Add(
                    new LocalizedValidationError(ApiMessageKeys.TelephoneRequiredForDialCode, fieldNumber));
            }
        }

        private static void ValidateEmail(
            string? email,
            string fieldName,
            List<LocalizedValidationError> errors)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            var emailValidator = new EmailAddressAttribute();

            if (!emailValidator.IsValid(email))
            {
                errors.Add(
                    fieldName == "Mail1" ? ApiValidationKeys.Mail1Email : ApiValidationKeys.Mail2Email);
            }
        }

        private static string? NormalizeString(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                CustomerType = customer.CustomerType,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                GovernmentId = customer.GovernmentId,
                PassportNo = customer.PassportNo,
                TaxNo = customer.TaxNo,
                Gender = customer.Gender,
                BirthDay = customer.BirthDay,
                CompanyName = customer.CompanyName,
                TaxOffice = customer.TaxOffice,
                DialCode1 = customer.DialCode1,
                Telephone1 = customer.Telephone1,
                Mail1 = customer.Mail1,
                DialCode2 = customer.DialCode2,
                Telephone2 = customer.Telephone2,
                Mail2 = customer.Mail2,
                CreatedDate = customer.CreatedDate,
                CreatedBy = customer.CreatedBy,
                UpdatedDate = customer.UpdatedDate,
                UpdatedBy = customer.UpdatedBy,
                Telephone1CallUri = PhoneNumberHelper.CreateCallUri(
    customer.DialCode1,
    customer.Telephone1),

                Telephone2CallUri = PhoneNumberHelper.CreateCallUri(
    customer.DialCode2,
    customer.Telephone2)
            };
        }

        public async Task<PagedResult<CustomerDto>> GetPagedAsync(
    CustomerListRequest request,
    CancellationToken cancellationToken = default)
        {
            if (request.CustomerType.HasValue &&
                !Enum.IsDefined(request.CustomerType.Value))
            {
                throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.CustomerType);
            }

            var search = NormalizeString(request.Search);
            var customerType = request.CustomerType;

            Expression<Func<Customer, bool>> predicate = x =>
                (!customerType.HasValue ||
                 x.CustomerType == customerType.Value)
                &&
                (
                    search == null ||

                    (x.FirstName != null &&
                     x.FirstName.Contains(search)) ||

                    (x.LastName != null &&
                     x.LastName.Contains(search)) ||

                    ((x.FirstName ?? "") + " " +
                     (x.LastName ?? "")).Contains(search) ||

                    (x.CompanyName != null &&
                     x.CompanyName.Contains(search)) ||

                    (x.GovernmentId != null &&
                     x.GovernmentId.Contains(search)) ||

                    (x.PassportNo != null &&
                     x.PassportNo.Contains(search)) ||

                    (x.TaxNo != null &&
                     x.TaxNo.Contains(search)) ||

                    (x.Telephone1 != null &&
                     x.Telephone1.Contains(search)) ||

                    (x.Telephone2 != null &&
                     x.Telephone2.Contains(search)) ||

                    (x.Mail1 != null &&
                     x.Mail1.Contains(search)) ||

                    (x.Mail2 != null &&
                     x.Mail2.Contains(search))
                );

            var sortBy = request.SortBy?
                .Trim()
                .ToLowerInvariant();

            var descending = request.SortDescending;

            Func<IQueryable<Customer>,
                IOrderedQueryable<Customer>> orderBy =
                sortBy switch
                {
                    "firstname" => q => descending
                        ? q.OrderByDescending(x => x.FirstName)
                        : q.OrderBy(x => x.FirstName),

                    "lastname" => q => descending
                        ? q.OrderByDescending(x => x.LastName)
                        : q.OrderBy(x => x.LastName),

                    "companyname" => q => descending
                        ? q.OrderByDescending(x => x.CompanyName)
                        : q.OrderBy(x => x.CompanyName),

                    "customertype" => q => descending
                        ? q.OrderByDescending(x => x.CustomerType)
                        : q.OrderBy(x => x.CustomerType),

                    "updateddate" => q => descending
                        ? q.OrderByDescending(x => x.UpdatedDate)
                        : q.OrderBy(x => x.UpdatedDate),

                    null or "" or "createddate" => q => descending
                        ? q.OrderByDescending(x => x.CreatedDate)
                        : q.OrderBy(x => x.CreatedDate),

                    _ => throw new ValidationException(
                        ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
                };

            var result = await _customerRepository.GetPagedAsync(
                request,
                orderBy,
                predicate,
                cancellationToken);

            return new PagedResult<CustomerDto>
            {
                Items = result.Items
                    .Select(MapToDto)
                    .ToList(),

                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }
    }
}