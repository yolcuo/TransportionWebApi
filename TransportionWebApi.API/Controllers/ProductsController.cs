using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Product;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.ProductView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Product);
            return Ok(ApiResponse<ProductDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.ProductView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(search);
            return Ok(ApiResponse<List<ProductDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.ProductCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<ProductDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.ProductUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Product);
            return Ok(ApiResponse<ProductDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.ProductDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Product);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.ProductView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
      [FromQuery] ProductListRequest request,
      CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<ProductDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
