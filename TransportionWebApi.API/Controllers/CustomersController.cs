using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Customer;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(
            ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] CustomerType? customerType = null,
            [FromQuery] string? search = null)
        {
            var customers = await _customerService.GetAllAsync(
                customerType,
                search);

            return Ok(
                ApiResponse<List<CustomerDto>>.Ok(customers));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                throw new NotFoundException("Customer not found.");

            return Ok(
                ApiResponse<CustomerDto>.Ok(customer));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCustomerDto request)
        {
            var customer = await _customerService.AddAsync(request);

            var response = ApiResponse<CustomerDto>.Ok(
                customer,
                "Customer created successfully.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCustomerDto request)
        {
            var customer = await _customerService.UpdateAsync(
                id,
                request);

            if (customer == null)
                throw new NotFoundException("Customer not found.");

            return Ok(
                ApiResponse<CustomerDto>.Ok(
                    customer,
                    "Customer updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _customerService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException("Customer not found.");

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    "Customer deleted successfully."));
        }
    }
}