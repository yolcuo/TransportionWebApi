using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportItem;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportItemService
    {
        Task<TransportItemDto?> GetByIdAsync(Guid id);

        Task<List<TransportItemDto>> GetAllAsync(Guid transportId);

        Task<TransportItemDto> AddAsync(CreateTransportItemDto request);

        Task<TransportItemDto?> UpdateAsync(Guid id, UpdateTransportItemDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<TransportItemDto>> GetPagedAsync(
    TransportItemListRequest request,
    CancellationToken cancellationToken = default);
    }
}
