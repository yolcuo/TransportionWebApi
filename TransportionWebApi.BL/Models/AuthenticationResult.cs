using TransportionWebApi.Entities.DTOs.Auth;

namespace TransportionWebApi.BL.Models
{
    public class AuthenticationResult
    {
        public string AccessToken { get; set; } = string.Empty;

        public DateTime AccessTokenExpirationDate { get; set; }

        public string RefreshToken { get; set; } = string.Empty;

        public DateTime RefreshTokenExpirationDate { get; set; }

        public Guid SessionId { get; set; }

        public CurrentUserDto User { get; set; } = new();
    }
}