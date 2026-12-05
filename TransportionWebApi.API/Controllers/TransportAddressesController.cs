using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportAddress;
using TransportionWebApi.Entities.Enums;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.Core.Constants;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportAddressesController : ControllerBase
    {
        private readonly ITransportAddressService _service;

        public TransportAddressesController(ITransportAddressService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.TransportAddressView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Transport Address not found.");
            return Ok(ApiResponse<TransportAddressDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportAddressView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);
            return Ok(ApiResponse<List<TransportAddressDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportAddressCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransportAddressDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<TransportAddressDto>.Ok(result, "Transport Address created successfully."));
        }

        [HasPermission(PermissionCodes.TransportAddressUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransportAddressDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Transport Address not found.");
            return Ok(ApiResponse<TransportAddressDto>.Ok(result, "Transport Address updated successfully."));
        }

        [HasPermission(PermissionCodes.TransportAddressDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Transport Address not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Transport Address deleted successfully."));
        }
    }
}
