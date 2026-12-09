using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Product;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto?> GetByIdAsync(Guid id);

        Task<List<ProductDto>> GetAllAsync(string? search = null);

        Task<ProductDto> AddAsync(CreateProductDto request);

        Task<ProductDto?> UpdateAsync(Guid id, UpdateProductDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<ProductDto>> GetPagedAsync(
    ProductListRequest request,
    CancellationToken cancellationToken = default);
    }
}
