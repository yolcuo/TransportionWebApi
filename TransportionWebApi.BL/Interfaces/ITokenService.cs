using TransportionWebApi.BL.Models;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITokenService
    {
        AccessTokenResult GenerateAccessToken(
            Personnel personnel,
            Guid sessionId);

        RefreshTokenResult GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);
    }
}