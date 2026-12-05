using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.TransportOfferHistory;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportOfferHistoriesController : ControllerBase
    {
        private readonly ITransportOfferHistoryService _service;

        public TransportOfferHistoriesController(
            ITransportOfferHistoryService service)
        {
            _service = service;
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                throw new NotFoundException(
                    "Transport Offer History not found.");

            return Ok(
                ApiResponse<TransportOfferHistoryDto>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportOfferView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid transportId)
        {
            var result = await _service.GetAllAsync(transportId);

            return Ok(
                ApiResponse<List<TransportOfferHistoryDto>>.Ok(result));
        }

        [HasPermission(PermissionCodes.TransportOfferCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTransportOfferHistoryDto request)
        {
            var result = await _service.AddAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                ApiResponse<TransportOfferHistoryDto>.Ok(
                    result,
                    "Transport Offer History created successfully."));
        }

        [DynamicPermission]
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] UpdateOfferStatusDto request)
        {
            var result = await _service.UpdateStatusAsync(id, request);

            if (result == null)
                throw new NotFoundException(
                    "Transport Offer History not found.");

            return Ok(
                ApiResponse<TransportOfferHistoryDto>.Ok(
                    result,
                    "Transport Offer History updated successfully."));
        }
    }
}