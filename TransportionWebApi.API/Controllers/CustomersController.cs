using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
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

        [HasPermission(PermissionCodes.CustomerView)]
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

        [HasPermission(PermissionCodes.CustomerView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                throw new NotFoundException("Customer not found.");

            return Ok(
                ApiResponse<CustomerDto>.Ok(customer));
        }

        [HasPermission(PermissionCodes.CustomerCreate)]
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

        [HasPermission(PermissionCodes.CustomerUpdate)]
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

        [HasPermission(PermissionCodes.CustomerDelete)]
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
        [HasPermission(PermissionCodes.CustomerView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] CustomerListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _customerService.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<CustomerDto>>.Ok(result));
        }
    }
}