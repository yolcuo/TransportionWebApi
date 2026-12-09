using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.CustomerAddress;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICustomerAddressService
    {
        Task<CustomerAddressDto?> GetByIdAsync(Guid id);

        Task<List<CustomerAddressDto>> GetAllAsync(Guid? customerId = null);

        Task<CustomerAddressDto> AddAsync(CreateCustomerAddressDto request);

        Task<CustomerAddressDto?> UpdateAsync(Guid id, UpdateCustomerAddressDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<CustomerAddressDto>> GetPagedAsync(
    CustomerAddressListRequest request,
    CancellationToken cancellationToken = default);
    }
}
