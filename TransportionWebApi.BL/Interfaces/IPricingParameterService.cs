using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.PricingParameter;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPricingParameterService
    {
        Task<PricingParameterDto?> GetByIdAsync(Guid id);

        Task<List<PricingParameterDto>> GetAllAsync(TransportType? transportType = null, TransportScope? transportScope = null, bool? isActive = null);

        Task<PricingParameterDto> AddAsync(CreatePricingParameterDto request);

        Task<PricingParameterDto?> UpdateAsync(Guid id, UpdatePricingParameterDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<PricingParameterDto>> GetPagedAsync(
    PricingParameterListRequest request,
    CancellationToken cancellationToken = default);
    }
}
