using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.AddressPricingParameter;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IAddressPricingParameterService
    {
        Task<AddressPricingParameterDto?> GetByIdAsync(Guid id);

        Task<List<AddressPricingParameterDto>> GetAllAsync(bool? isActive = null);

        Task<AddressPricingParameterDto> AddAsync(CreateAddressPricingParameterDto request);

        Task<AddressPricingParameterDto?> UpdateAsync(Guid id, UpdateAddressPricingParameterDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<AddressPricingParameterDto>> GetPagedAsync(
    AddressPricingParameterListRequest request,
    CancellationToken cancellationToken = default);
    }
}
