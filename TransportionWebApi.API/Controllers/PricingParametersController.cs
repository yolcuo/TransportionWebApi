using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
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

        [HasPermission(PermissionCodes.PricingParameterView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PricingParameter);
            return Ok(ApiResponse<PricingParameterDto>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PricingParameterView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TransportType? transportType = null, [FromQuery] TransportScope? transportScope = null, [FromQuery] bool? isActive = null)
        {
            var result = await _service.GetAllAsync(transportType, transportScope, isActive);
            return Ok(ApiResponse<List<PricingParameterDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PricingParameterCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePricingParameterDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<PricingParameterDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.PricingParameterUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePricingParameterDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PricingParameter);
            return Ok(ApiResponse<PricingParameterDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.PricingParameterDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PricingParameter);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.PricingParameterView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PricingParameterListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<PricingParameterDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
