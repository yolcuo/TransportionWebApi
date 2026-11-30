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
        private readonly IPersonnelService _personnelService;

        public PersonnelsController(
            IPersonnelService personnelService)
        {
            _personnelService = personnelService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var personnels = await _personnelService.GetAllAsync();

            return Ok(
                ApiResponse<List<PersonnelDto>>.Ok(personnels));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var personnel = await _personnelService.GetByIdAsync(id);

            if (personnel == null)
                throw new NotFoundException("Personnel not found.");

            return Ok(
                ApiResponse<PersonnelDto>.Ok(personnel));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePersonnelDto request)
        {
            var personnel = await _personnelService.AddAsync(request);

            var response = ApiResponse<PersonnelDto>.Ok(
                personnel,
                "Personnel created successfully.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = personnel.Id },
                response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdatePersonnelDto request)
        {
            var personnel = await _personnelService.UpdateAsync(
                id,
                request);

            if (personnel == null)
                throw new NotFoundException("Personnel not found.");

            return Ok(
                ApiResponse<PersonnelDto>.Ok(
                    personnel,
                    "Personnel updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _personnelService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException("Personnel not found.");

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    "Personnel deleted successfully."));
        }
    }
}