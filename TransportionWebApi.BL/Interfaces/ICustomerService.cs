using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Customer;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto?> GetByIdAsync(Guid id);

        Task<List<CustomerDto>> GetAllAsync(
            CustomerType? customerType = null,
            string? search = null);

        Task<CustomerDto> AddAsync(
            CreateCustomerDto request);

        Task<CustomerDto?> UpdateAsync(
            Guid id,
            UpdateCustomerDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<CustomerDto>> GetPagedAsync(
    CustomerListRequest request,
    CancellationToken cancellationToken = default);
    }
}