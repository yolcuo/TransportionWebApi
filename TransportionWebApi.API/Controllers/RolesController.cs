using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Permission;
using TransportionWebApi.Entities.DTOs.Role;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;

        public RolesController(IRoleService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.RoleView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] bool? isActive = null,
            [FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(
                isActive,
                search);

            return Ok(
                ApiResponse<List<RoleDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.RoleView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.Role);
            }

            return Ok(
                ApiResponse<RoleDto>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.RoleCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRoleDto request)
        {
            var result = await _service.AddAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                ApiResponse<RoleDto>.Ok(
                    result,
                    ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.RoleUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateRoleDto request)
        {
            var result = await _service.UpdateAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.Role);
            }

            return Ok(
                ApiResponse<RoleDto>.Ok(
                    result,
                    ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.RoleDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.Role);
            }

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    ApiMessageKeys.RecordDeleted));
        }

        [HasPermission(PermissionCodes.RoleView)]
        [HttpGet("{id:guid}/permissions")]
        public async Task<IActionResult> GetPermissions(
            Guid id)
        {
            var result =
                await _service.GetPermissionsAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.Role);
            }

            return Ok(
                ApiResponse<List<PermissionDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.RoleManagePermissions)]
        [HttpPut("{id:guid}/permissions")]
        public async Task<IActionResult> UpdatePermissions(
            Guid id,
            [FromBody] UpdateRolePermissionsDto request)
        {
            var result =
                await _service.UpdatePermissionsAsync(
                    id,
                    request);

            if (result == null)
            {
                throw new NotFoundException(
                    ApiMessageKeys.EntityNotFound,
                    ApiEntityKeys.Role);
            }

            return Ok(
                ApiResponse<List<PermissionDto>>.Ok(
                    result,
                    ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.RoleView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] RoleListRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<RoleDto>>.Ok(
                    result,
                    ApiMessageKeys.Success));
        }
    }
}