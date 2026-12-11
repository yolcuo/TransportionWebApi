using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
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

        [HasPermission(PermissionCodes.CompanyAddressView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CompanyAddress);
            return Ok(ApiResponse<CompanyAddressDto>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CompanyAddressView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? companyId = null)
        {
            var result = await _service.GetAllAsync(companyId);
            return Ok(ApiResponse<List<CompanyAddressDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CompanyAddressCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyAddressDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<CompanyAddressDto>.Ok(result, ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.CompanyAddressUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCompanyAddressDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CompanyAddress);
            return Ok(ApiResponse<CompanyAddressDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.CompanyAddressDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.CompanyAddress);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.CompanyAddressView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] CompanyAddressListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<CompanyAddressDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
