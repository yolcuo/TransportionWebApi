using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Controllers
{
    [NonController]
    [ApiController]
    [Route("api/[controller]")]
    public class MapsController : ControllerBase
    {
        private readonly IDistanceService _distanceService;

        public MapsController(
            IDistanceService distanceService)
        {
            _distanceService = distanceService;
        }

        [HttpGet("distance")]
        public async Task<IActionResult> GetDistance(
            [FromQuery] decimal originLatitude,
            [FromQuery] decimal originLongitude,
            [FromQuery] decimal destinationLatitude,
            [FromQuery] decimal destinationLongitude)
        {
            var distanceKm =
                await _distanceService.GetDistanceKmAsync(
                    originLatitude,
                    originLongitude,
                    destinationLatitude,
                    destinationLongitude);

            return Ok(ApiResponse<decimal>.Ok(distanceKm,
        ApiMessageKeys.Success));
        }
    }
}