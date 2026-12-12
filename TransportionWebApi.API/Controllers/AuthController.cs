using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using System.IdentityModel.Tokens.Jwt;
using TransportionWebApi.API.Helpers;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Auth;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly AuthCookieHelper _cookieHelper;
        private readonly IStringLocalizer<ApiMessages> _localizer;

        public AuthController(
            IAuthService authService,
            AuthCookieHelper cookieHelper,
            IStringLocalizer<ApiMessages> localizer)
        {
            _authService = authService;
            _cookieHelper = cookieHelper;
            _localizer = localizer;
        }

        // LOGIN

        [AllowAnonymous]
        [EnableRateLimiting("AuthSensitive")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto request, [FromHeader(Name = "X-Transportion-Request")]
string? transportionRequest)
        {
            ValidateTransportionRequest(transportionRequest);
            var result = await _authService.LoginAsync(
                request,
                GetIpAddress(),
                GetUserAgent());

            _cookieHelper.SetRefreshToken(
                Response,
                result.RefreshToken,
                result.RefreshTokenExpirationDate);

            var response = new LoginResponseDto
            {
                AccessToken = result.AccessToken,

                TokenType = "Bearer",

                AccessTokenExpirationDate =
                    result.AccessTokenExpirationDate,

                RefreshTokenExpirationDate =
                    result.RefreshTokenExpirationDate,

                User = result.User
            };

            return Ok(
     ApiResponse<LoginResponseDto>.Ok(
         response,
         _localizer[ApiMessageKeys.LoginSuccessful].Value));
        }

        // REFRESH

        [AllowAnonymous]
        [EnableRateLimiting("AuthSensitive")]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromHeader(Name = "X-Transportion-Request")]
string? transportionRequest)
        {
            ValidateTransportionRequest(transportionRequest);
            var refreshToken =
                _cookieHelper.GetRefreshToken(Request);

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new UnauthorizedException(
                    ApiMessageKeys.RefreshTokenMissing);
            }

            TransportionWebApi.BL.Models.AuthenticationResult result;

            try
            {
                result = await _authService.RefreshAsync(
                    refreshToken,
                    GetIpAddress(),
                    GetUserAgent());
            }
            catch (UnauthorizedException)
            {
                _cookieHelper.DeleteRefreshToken(Response);

                throw;
            }

            _cookieHelper.SetRefreshToken(
                Response,
                result.RefreshToken,
                result.RefreshTokenExpirationDate);

            var response = new RefreshTokenResponseDto
            {
                AccessToken = result.AccessToken,

                TokenType = "Bearer",

                AccessTokenExpirationDate =
                    result.AccessTokenExpirationDate,

                RefreshTokenExpirationDate =
                    result.RefreshTokenExpirationDate,

                User = result.User
            };

            return Ok(
    ApiResponse<RefreshTokenResponseDto>.Ok(
        response,
        _localizer[ApiMessageKeys.TokenRefreshed].Value));
        }

        // LOGOUT

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromHeader(Name = "X-Transportion-Request")]
string? transportionRequest)
        {
            ValidateTransportionRequest(transportionRequest);
            var personnelId = GetPersonnelId();

            var sessionId = GetSessionId();

            await _authService.LogoutAsync(
                personnelId,
                sessionId,
                GetIpAddress());

            _cookieHelper.DeleteRefreshToken(Response);

            return Ok(
     ApiResponse<bool>.Ok(
         true,
         _localizer[ApiMessageKeys.LogoutSuccessful].Value));
        }

        // CURRENT USER

        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var personnelId = GetPersonnelId();

            var result =
                await _authService.GetCurrentUserAsync(
                    personnelId);

            return Ok(
    ApiResponse<CurrentUserDto>.Ok(
        result,
        _localizer[ApiMessageKeys.Success].Value));
        }

        // CHANGE PASSWORD

        [EnableRateLimiting("AuthSensitive")]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDto request, [FromHeader(Name = "X-Transportion-Request")]
string? transportionRequest)
        {
            ValidateTransportionRequest(transportionRequest);
            var personnelId = GetPersonnelId();

            var sessionId = GetSessionId();

            await _authService.ChangePasswordAsync(
                personnelId,
                sessionId,
                request,
                GetIpAddress());

            _cookieHelper.DeleteRefreshToken(Response);

            return Ok(
    ApiResponse<bool>.Ok(
        true,
        _localizer[ApiMessageKeys.PasswordChanged].Value));
        }

        // PRIVATE METHODS

        private Guid GetPersonnelId()
        {
            var claim = User.FindFirst(
                JwtRegisteredClaimNames.Sub);

            if (claim == null ||
                !Guid.TryParse(claim.Value, out var personnelId) ||
                personnelId == Guid.Empty)
            {
                throw new UnauthorizedException(
                    ApiMessageKeys.InvalidPersonnelIdentity);
            }

            return personnelId;
        }

        private Guid GetSessionId()
        {
            var claim = User.FindFirst(
                CustomClaimTypes.SessionId);

            if (claim == null ||
                !Guid.TryParse(claim.Value, out var sessionId) ||
                sessionId == Guid.Empty)
            {
                throw new UnauthorizedException(
                    ApiMessageKeys.InvalidSessionIdentity);
            }

            return sessionId;
        }

        private string? GetIpAddress()
        {
            return HttpContext.Connection
                .RemoteIpAddress?
                .ToString();
        }

        private string? GetUserAgent()
        {
            return Request.Headers["User-Agent"]
                .ToString();
        }
        private static void ValidateTransportionRequest(
    string? transportionRequest)
        {
            if (!string.Equals(
                transportionRequest,
                "1",
                StringComparison.Ordinal))
            {
                throw new ValidationException(
                    ApiMessageKeys.InvalidAuthRequestHeader);
            }
        }
    }
}