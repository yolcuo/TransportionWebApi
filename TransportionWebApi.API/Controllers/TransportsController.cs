using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Services;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Transport;
using TransportionWebApi.Entities.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportsController : ControllerBase
    {
        private readonly ITransportService _service;

        public TransportsController(ITransportService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.TransportView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            return Ok(ApiResponse<TransportDto>.Ok(result,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? customerId = null, [FromQuery] TransportStatus? status = null, [FromQuery] string? search = null)
        {
            var result = await _service.GetAllAsync(customerId, status, search);
            return Ok(ApiResponse<List<TransportDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransportDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<TransportDto>.Ok(result,
    ApiMessageKeys.RecordCreated));
        }

        [HasPermission(PermissionCodes.TransportUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransportDto request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            return Ok(ApiResponse<TransportDto>.Ok(result, ApiMessageKeys.RecordUpdated));
        }

        [DynamicPermission]
        [HasPermission(PermissionCodes.TransportUpdate)]
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTransportStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            return Ok(ApiResponse<TransportDto>.Ok(result, ApiMessageKeys.TransportStatusUpdated));
        }

        [HasPermission(PermissionCodes.TransportUpdate)]
        [HttpPut("{id:guid}/actual-dates")]
        public async Task<IActionResult> UpdateActualDates(Guid id, [FromBody] UpdateTransportActualDatesDto request)
        {
            var result = await _service.UpdateActualDatesAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            return Ok(ApiResponse<TransportDto>.Ok(result, ApiMessageKeys.TransportActualDatesUpdated));
        }

        [HasPermission(PermissionCodes.TransportDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            return Ok(ApiResponse<bool>.Ok(true, ApiMessageKeys.RecordDeleted));
        }

        [HasPermission(PermissionCodes.TransportUpdate)]
        [HttpPut("{id:guid}/distances")]
        public async Task<IActionResult> UpdateDistances(
     Guid id,
     [FromBody] UpdateTransportDistanceDto request)
        {
            var result = await _service.UpdateDistancesAsync(
                id,
                request);

            if (result == null)
            {
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
            }

            return Ok(
                ApiResponse<TransportDto>.Ok(
                    result, ApiMessageKeys.TransportDistancesUpdated));
        }
        
        [HasPermission(PermissionCodes.TransportView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] TransportListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<TransportDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
