using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.AddressPricingParameter;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressPricingParametersController : ControllerBase
    {
        private readonly IAddressPricingParameterService _service;

        public AddressPricingParametersController(IAddressPricingParameterService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.AddressPricingParameterView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.AddressPricingParameter);
            return Ok(ApiResponse<AddressPricingParameterDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.AddressPricingParameterView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive = null)
        {
            var result = await _service.GetAllAsync(isActive);
            return Ok(ApiResponse<List<AddressPricingParameterDto>>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.AddressPricingParameterCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAddressPricingParameterDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<AddressPricingParameterDto>.Ok(result,
    ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.AddressPricingParameterUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAddressPricingParameterDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.AddressPricingParameter);
            return Ok(ApiResponse<AddressPricingParameterDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.AddressPricingParameterDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.AddressPricingParameter);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.AddressPricingParameterView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] AddressPricingParameterListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<AddressPricingParameterDto>>.Ok(result, ApiMessageKeys.Success));
        }

    }
}
