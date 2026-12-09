using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.ItemCategory;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemCategoriesController : ControllerBase
    {
        private readonly IItemCategoryService _service;

        public ItemCategoriesController(IItemCategoryService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.ItemCategoryView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Item Category not found.");
            return Ok(ApiResponse<ItemCategoryDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.ItemCategoryView)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(ApiResponse<List<ItemCategoryDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.ItemCategoryCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateItemCategoryDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<ItemCategoryDto>.Ok(result, "Item Category created successfully."));
        }

        [HasPermission(PermissionCodes.ItemCategoryUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateItemCategoryDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Item Category not found.");
            return Ok(ApiResponse<ItemCategoryDto>.Ok(result, "Item Category updated successfully."));
        }

        [HasPermission(PermissionCodes.ItemCategoryDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Item Category not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Item Category deleted successfully."));
        }

        [HasPermission(PermissionCodes.ItemCategoryView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PaginationRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<ItemCategoryDto>>.Ok(result));
        }
    }
}
