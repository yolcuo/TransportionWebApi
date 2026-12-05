using TransportionWebApi.BL.Models;
using TransportionWebApi.Entities.DTOs.Auth;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IAuthService
    {
        Task<AuthenticationResult> LoginAsync(
            LoginDto request,
            string? ipAddress,
            string? userAgent);

        Task<AuthenticationResult> RefreshAsync(
            string refreshToken,
            string? ipAddress,
            string? userAgent);

        Task LogoutAsync(
            Guid personnelId,
            Guid sessionId,
            string? ipAddress);

        Task<CurrentUserDto> GetCurrentUserAsync(
            Guid personnelId);

        Task ChangePasswordAsync(
            Guid personnelId,
            Guid sessionId,
            ChangePasswordDto request,
            string? ipAddress);

        Task<SessionValidationResult> ValidateSessionAsync(
            Guid personnelId,
            Guid sessionId);
    }
}