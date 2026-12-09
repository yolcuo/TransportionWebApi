using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Item;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IItemService
    {
        Task<ItemDto?> GetByIdAsync(Guid id);

        Task<List<ItemDto>> GetAllAsync(Guid? categoryId = null, string? search = null);

        Task<ItemDto> AddAsync(CreateItemDto request);

        Task<ItemDto?> UpdateAsync(Guid id, UpdateItemDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<ItemDto>> GetPagedAsync(
    ItemListRequest request,
    CancellationToken cancellationToken = default);
    }
}
