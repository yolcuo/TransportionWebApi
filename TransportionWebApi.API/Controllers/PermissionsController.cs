using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Permission;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _service;

        public PermissionsController(
            IPermissionService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.PermissionView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? module = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(
                module,
                isActive,
                search);

            return Ok(
                ApiResponse<List<PermissionDto>>.Ok(
                    result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PermissionView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Permission);
            }

            return Ok(
                ApiResponse<PermissionDto>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PermissionView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PermissionListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<PermissionDto>>.Ok(result, ApiMessageKeys.Success));
        }

    }
}