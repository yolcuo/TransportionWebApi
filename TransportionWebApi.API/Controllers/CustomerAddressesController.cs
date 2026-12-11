using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.CompanyAddress;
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

        [HasPermission(PermissionCodes.CustomerAddressView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CustomerAddress);
            return Ok(ApiResponse<CustomerAddressDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CustomerAddressView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? customerId = null)
        {
            var result = await _service.GetAllAsync(customerId);
            return Ok(ApiResponse<List<CustomerAddressDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CustomerAddressCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerAddressDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<CustomerAddressDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.CustomerAddressUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerAddressDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CustomerAddress);
            return Ok(ApiResponse<CustomerAddressDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.CustomerAddressDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CustomerAddress);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.CustomerAddressView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] CustomerAddressListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<CustomerAddressDto>>.Ok(result, ApiMessageKeys.Success));
        }
        
    }
}
