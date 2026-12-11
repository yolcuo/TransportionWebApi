using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.PostalCode;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostalCodesController : ControllerBase
    {
        private readonly IPostalCodeService _postalCodeService;

        public PostalCodesController(
            IPostalCodeService postalCodeService)
        {
            _postalCodeService = postalCodeService;
        }

        [HasPermission(PermissionCodes.PostalCodeView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? cityId = null)
        {
            var postalCodes = await _postalCodeService
                .GetAllAsync(cityId);

            return Ok(
                ApiResponse<List<PostalCodeDto>>.Ok(postalCodes,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PostalCodeView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var postalCode = await _postalCodeService
                .GetByIdAsync(id);

            if (postalCode == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);

            return Ok(
                ApiResponse<PostalCodeDto>.Ok(postalCode, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.PostalCodeCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePostalCodeDto request)
        {
            var postalCode = await _postalCodeService
                .AddAsync(request);

            var response = ApiResponse<PostalCodeDto>.Ok(
                postalCode, ApiMessageKeys.RecordCreated);

            return CreatedAtAction(
                nameof(GetById),
                new { id = postalCode.Id },
                response);
        }

        [HasPermission(PermissionCodes.PostalCodeUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdatePostalCodeDto request)
        {
            var postalCode = await _postalCodeService
                .UpdateAsync(id, request);

            if (postalCode == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);

            return Ok(
                ApiResponse<PostalCodeDto>.Ok(
                    postalCode, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.PostalCodeDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _postalCodeService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.PostalCode);

            return Ok(
                ApiResponse<bool>.Ok(
                    true, ApiMessageKeys.RecordDeleted));
        }
        [HasPermission(PermissionCodes.PostalCodeView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PostalCodeListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _postalCodeService.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<PostalCodeDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}