using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Role;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();

            return Ok(
                ApiResponse<List<RoleDto>>.Ok(roles));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var role = await _roleService.GetByIdAsync(id);

            if (role == null)
                throw new NotFoundException("Role not found.");

            return Ok(
                ApiResponse<RoleDto>.Ok(role));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateRoleDto request)
        {
            var role = await _roleService.AddAsync(request);

            var response = ApiResponse<RoleDto>.Ok(
                role,
                "Role created successfully.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = role.Id },
                response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateRoleDto request)
        {
            var role = await _roleService.UpdateAsync(id, request);

            if (role == null)
                throw new NotFoundException("Role not found.");

            return Ok(
                ApiResponse<RoleDto>.Ok(
                    role,
                    "Role updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _roleService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException("Role not found.");

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    "Role deleted successfully."));
        }
    }
}