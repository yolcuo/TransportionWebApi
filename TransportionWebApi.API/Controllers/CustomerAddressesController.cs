using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.CustomerAddress;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerAddressesController : ControllerBase
    {
        private readonly ICustomerAddressService _service;

        public CustomerAddressesController(ICustomerAddressService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException("Customer Address not found.");
            return Ok(ApiResponse<CustomerAddressDto>.Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? customerId = null)
        {
            var result = await _service.GetAllAsync(customerId);
            return Ok(ApiResponse<List<CustomerAddressDto>>.Ok(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerAddressDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<CustomerAddressDto>.Ok(result, "Customer Address created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerAddressDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException("Customer Address not found.");
            return Ok(ApiResponse<CustomerAddressDto>.Ok(result, "Customer Address updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException("Customer Address not found.");
            return Ok(ApiResponse<bool>.Ok(true, "Customer Address deleted successfully."));
        }
    }
}
