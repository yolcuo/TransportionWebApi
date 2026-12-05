using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportAssignment;
using TransportionWebApi.Entities.Enums;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.Core.Constants;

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
                throw new NotFoundException("Transport Assignment not found.");
            return Ok(ApiResponse<TransportAssignmentDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);
            return Ok(ApiResponse<List<TransportAssignmentDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportAssignmentView)]
        [HttpGet("current/{transportId:guid}")]
        public async Task<IActionResult> GetCurrent(Guid transportId)
        {
            var result = await _service.GetCurrentAsync(transportId);
            if (result == null)
                throw new NotFoundException("Transport Assignment not found.");
            return Ok(ApiResponse<TransportAssignmentDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportAssignmentCreate)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransportAssignmentDto request)
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id },
                ApiResponse<TransportAssignmentDto>.Ok(result, "Transport Assignment created successfully."));
        }

        [HasPermission(PermissionCodes.TransportAssignmentManageStatus)]
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTransportAssignmentStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(id, request);
            if (result == null)
                throw new NotFoundException("Transport Assignment not found.");
            return Ok(ApiResponse<TransportAssignmentDto>.Ok(result, "Transport Assignment updated successfully."));
        }
    }
}
