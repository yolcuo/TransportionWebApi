using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Item;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemsController(IItemService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.ItemView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Item not found.");
            return Ok(ApiResponse<ItemDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.ItemView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? categoryId = null, [FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(categoryId, search);
            return Ok(ApiResponse<List<ItemDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.ItemCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateItemDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<ItemDto>.Ok(result, "Item created successfully."));
        }

        [HasPermission(PermissionCodes.ItemUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateItemDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Item not found.");
            return Ok(ApiResponse<ItemDto>.Ok(result, "Item updated successfully."));
        }

        [HasPermission(PermissionCodes.ItemDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Item not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Item deleted successfully."));
        }
        [HasPermission(PermissionCodes.ItemView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] ItemListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<ItemDto>>.Ok(result));
        }
    }
}
