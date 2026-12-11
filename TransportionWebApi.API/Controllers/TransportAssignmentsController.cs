using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportAssignment;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportAssignmentsController : ControllerBase
    {
        private readonly ITransportAssignmentService _service;

        public TransportAssignmentsController(ITransportAssignmentService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportAssignment);
            return Ok(ApiResponse<TransportAssignmentDto>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);
            return Ok(ApiResponse<List<TransportAssignmentDto>>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet("current/{transportId:guid}")]
        public async Task<IActionResult> GetCurrent(Guid transportId)
        {
            var result = await _service.GetCurrentAsync(transportId);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportAssignment);
            return Ok(ApiResponse<TransportAssignmentDto>.Ok(result, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.TransportAssignmentCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransportAssignmentDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(
     nameof(GetById),
     new { id = result.Id },
     ApiResponse<TransportAssignmentDto>.Ok(
         result,
         ApiMessageKeys.TransportAssignmentCreated));
        }

        [HasPermission(PermissionCodes.TransportAssignmentManageStatus)]
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTransportAssignmentStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(id, request);
            if (result == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.TransportAssignment);
            return Ok(
                ApiResponse<TransportAssignmentDto>.Ok(
                    result,
                    ApiMessageKeys.TransportAssignmentStatusUpdated));
        }
        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] TransportAssignmentListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPagedAsync(
                request, cancellationToken);

            return Ok(
                ApiResponse<PagedResult<TransportAssignmentDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}
