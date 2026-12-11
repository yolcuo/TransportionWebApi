using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Dashboard;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;
        private readonly IStringLocalizer<ApiMessages> _localizer;

        public DashboardController(
            IDashboardService service, IStringLocalizer<ApiMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        // SUMMARY

        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary(
            [FromQuery] DashboardSummaryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetSummaryAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<DashboardSummaryDto>
                    .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }

        // TRANSPORT TREND

        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("transport-trend")]
        public async Task<IActionResult> GetTransportTrend(
            [FromQuery] DashboardSummaryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetTransportTrendAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<List<DashboardTransportTrendDto>>
                    .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }

        // OFFER TREND

        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("offer-trend")]
        public async Task<IActionResult> GetOfferTrend(
            [FromQuery] DashboardSummaryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetOfferTrendAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<List<DashboardOfferTrendDto>>
                    .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }
        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("company-statistics")]
        public async Task<IActionResult> GetCompanyStatistics(
    [FromQuery] DashboardSummaryRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetCompanyStatisticsAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<List<DashboardCompanyStatisticsDto>>
                    .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }
        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("personnel-statistics")]
        public async Task<IActionResult> GetPersonnelStatistics(
    [FromQuery] DashboardSummaryRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetPersonnelStatisticsAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<List<DashboardPersonnelStatisticsDto>>
                   .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }

        [HasPermission(PermissionCodes.DashboardView)]
        [HttpGet("upcoming-transports")]
        public async Task<IActionResult> GetUpcomingTransports(
    [FromQuery] DashboardUpcomingTransportsRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetUpcomingTransportsAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<List<DashboardUpcomingTransportDto>>
                    .Ok(result, _localizer[ApiMessageKeys.Success].Value));
        }
    }
}