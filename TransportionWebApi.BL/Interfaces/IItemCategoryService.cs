using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.ItemCategory;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IItemCategoryService
    {
        Task<ItemCategoryDto?> GetByIdAsync(Guid id);

        Task<List<ItemCategoryDto>> GetAllAsync();

        Task<ItemCategoryDto> AddAsync(CreateItemCategoryDto request);

        Task<ItemCategoryDto?> UpdateAsync(Guid id, UpdateItemCategoryDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<ItemCategoryDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default);
    }
}
