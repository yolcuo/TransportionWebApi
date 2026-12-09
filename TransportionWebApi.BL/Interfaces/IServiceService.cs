using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Service;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IServiceService
    {
        Task<ServiceDto?> GetByIdAsync(Guid id);

        Task<List<ServiceDto>> GetAllAsync(string? search = null);

        Task<ServiceDto> AddAsync(CreateServiceDto request);

        Task<ServiceDto?> UpdateAsync(Guid id, UpdateServiceDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<ServiceDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default);
    }
}
