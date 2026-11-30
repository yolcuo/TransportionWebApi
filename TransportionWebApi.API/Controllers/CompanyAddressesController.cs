using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.CompanyAddress;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyAddressesController : ControllerBase
    {
        private readonly ICompanyAddressService _service;

        public CompanyAddressesController(ICompanyAddressService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Company Address not found.");
            return Ok(ApiResponse<CompanyAddressDto>.Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? companyId = null)
        {
            var result = await _service.GetAllAsync(companyId);
            return Ok(ApiResponse<List<CompanyAddressDto>>.Ok(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyAddressDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<CompanyAddressDto>.Ok(result, "Company Address created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCompanyAddressDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Company Address not found.");
            return Ok(ApiResponse<CompanyAddressDto>.Ok(result, "Company Address updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Company Address not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Company Address deleted successfully."));
        }
    }
}
