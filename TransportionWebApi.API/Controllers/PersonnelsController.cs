using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Personnel;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonnelsController : ControllerBase
    {
        private readonly IPersonnelService _service;

        public PersonnelsController(
            IPersonnelService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? roleId = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(
                roleId,
                isActive,
                search);

            return Ok(
                ApiResponse<List<PersonnelDto>>.Ok(result));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePersonnelDto request)
        {
            var result = await _service.AddAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdatePersonnelDto request)
        {
            var result = await _service.UpdateAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    "Personnel deleted successfully."));
        }

        [HttpPut("{id:guid}/roles")]
        public async Task<IActionResult> UpdateRoles(
            Guid id,
            [FromBody] UpdatePersonnelRolesDto request)
        {
            var result = await _service.UpdateRolesAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel roles updated successfully."));
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] UpdatePersonnelStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel status updated successfully."));
        }
        [NonAction]
        [HttpPut("{id:guid}/account")]
        public async Task<IActionResult> UpdateAccount(
    Guid id,
    [FromBody] UpdatePersonnelAccountDto request)
        {
            var result = await _service.UpdateAccountAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel login account updated successfully."));
        }
        [NonAction]
        [HttpPost("{id:guid}/reset-password")]
        public async Task<IActionResult> ResetPassword(
    Guid id,
    [FromBody] ResetPersonnelPasswordDto request)
        {
            var result = await _service.ResetPasswordAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(
                    "Personnel not found.");
            }

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    result,
                    "Personnel password reset successfully."));
        }
    }
}