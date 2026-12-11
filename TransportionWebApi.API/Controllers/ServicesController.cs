using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Service;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _service;

        public ServicesController(IServiceService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.ServiceView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Service);
            return Ok(ApiResponse<ServiceDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.ServiceView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(search);
            return Ok(ApiResponse<List<ServiceDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.ServiceCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<ServiceDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.ServiceUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Service);
            return Ok(ApiResponse<ServiceDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.ServiceDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Service);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.ServiceView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PaginationRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<ServiceDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
