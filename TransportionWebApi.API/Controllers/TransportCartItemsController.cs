using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportCartItem;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportCartItemsController : ControllerBase
    {
        private readonly ITransportCartItemService _service;

        public TransportCartItemsController(ITransportCartItemService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.TransportCartItemView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportCartItem);
            return Ok(ApiResponse<TransportCartItemDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportCartItemView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);
            return Ok(ApiResponse<List<TransportCartItemDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportCartItemCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransportCartItemDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<TransportCartItemDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.TransportCartItemUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransportCartItemDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportCartItem);
            return Ok(ApiResponse<TransportCartItemDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.TransportCartItemDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportCartItem);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.TransportCartItemView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] TransportCartItemListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<TransportCartItemDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
