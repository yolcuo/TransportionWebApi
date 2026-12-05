using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.PriceCalculation;
using TransportionWebApi.Entities.Enums;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.Core.Constants;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PriceCalculationsController : ControllerBase
    {
        private readonly IPriceCalculationService _service;

        public PriceCalculationsController(IPriceCalculationService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.PriceCalculationView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Price Calculation not found.");
            return Ok(ApiResponse<PriceCalculationDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.PriceCalculationView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);
            return Ok(ApiResponse<List<PriceCalculationDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.PriceCalculationView)]
        [HttpGet("current/{transportId:guid}")]
        public async Task<IActionResult> GetCurrent(Guid transportId)
        {
            var result = await _service.GetCurrentAsync(transportId);
            if (result == null)
                throw new NotFoundException("Price Calculation not found.");
            return Ok(ApiResponse<PriceCalculationDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.PriceCalculationView)]
        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] CalculatePriceDto request)
        {
            var result = await _service.CalculateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<PriceCalculationDto>.Ok(result, "Price Calculation created successfully."));
        }
    }
}
