namespace TransportionWebApi.Entities.DTOs.Auth
{
    public class RefreshTokenResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";

        public DateTime AccessTokenExpirationDate { get; set; }

        public DateTime RefreshTokenExpirationDate { get; set; }

        public CurrentUserDto User { get; set; } = new();
    }
}