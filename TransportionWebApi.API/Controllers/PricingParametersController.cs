using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.PricingParameter;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricingParametersController : ControllerBase
    {
        private readonly IPricingParameterService _service;

        public PricingParametersController(IPricingParameterService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Pricing Parameter not found.");
            return Ok(ApiResponse<PricingParameterDto>.Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TransportType? transportType = null, [FromQuery] TransportScope? transportScope = null, [FromQuery] bool? isActive = null)
        {
            var result = await _service.GetAllAsync(transportType, transportScope, isActive);
            return Ok(ApiResponse<List<PricingParameterDto>>.Ok(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePricingParameterDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<PricingParameterDto>.Ok(result, "Pricing Parameter created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePricingParameterDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Pricing Parameter not found.");
            return Ok(ApiResponse<PricingParameterDto>.Ok(result, "Pricing Parameter updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Pricing Parameter not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Pricing Parameter deleted successfully."));
        }
    }
}
