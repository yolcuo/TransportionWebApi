using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Personnel;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public class ProfileController : ControllerBase
    {
        private readonly IPersonnelPreferenceService _service;

        private readonly IStringLocalizer<ApiMessages> _localizer;

        public ProfileController(
            IPersonnelPreferenceService service,
            IStringLocalizer<ApiMessages> localizer)
        {
            _service = service;
            _localizer = localizer;
        }

        [HttpGet("language")]
        public async Task<IActionResult> GetLanguage()
        {
            var result = await _service.GetLanguageAsync();

            return Ok(
                ApiResponse<PreferredLanguageDto>.Ok(
                    result,
                    _localizer[ApiMessageKeys.Success].Value));
        }

        [HttpPut("language")]
        public async Task<IActionResult> UpdateLanguage(
            [FromBody] UpdatePreferredLanguageDto request)
        {
            var result = await _service
                .UpdateLanguageAsync(request);

            return Ok(
                ApiResponse<PreferredLanguageDto>.Ok(
                    result,
                    _localizer[
                        ApiMessageKeys.LanguagePreferenceUpdated
                    ].Value));
        }
    }
}