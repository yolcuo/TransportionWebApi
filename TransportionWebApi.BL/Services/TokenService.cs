using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class TokenService : ITokenService
    {
        private const int RefreshTokenByteLength = 64;

        private readonly JwtOptions _options;

        private readonly SigningCredentials _signingCredentials;

        public TokenService(
            IOptions<JwtOptions> options)
        {
            _options = options.Value;

            ValidateOptions();

            var keyBytes =
                Convert.FromBase64String(_options.SecretKey);

            var securityKey =
                new SymmetricSecurityKey(keyBytes);

            _signingCredentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);
        }

        public AccessTokenResult GenerateAccessToken(
            Personnel personnel,
            Guid sessionId)
        {
            ArgumentNullException.ThrowIfNull(personnel);

            if (personnel.Id == Guid.Empty)
            {
                throw new ArgumentException(
                    "Personnel ID is invalid.",
                    nameof(personnel));
            }

            if (sessionId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Session ID is invalid.",
                    nameof(sessionId));
            }

            if (!personnel.IsActive ||
                personnel.IsDeleted ||
                string.IsNullOrWhiteSpace(personnel.Username) ||
                string.IsNullOrWhiteSpace(personnel.PasswordHash))
            {
                throw new InvalidOperationException(
                    "Personnel does not have an active login account.");
            }

            var now = DateTime.UtcNow;

            var expirationDate = now.AddMinutes(
                _options.AccessTokenExpirationMinutes);

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    personnel.Id.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.UniqueName,
                    personnel.Username),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()),

                new Claim(
                    CustomClaimTypes.SessionId,
                    sessionId.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Iat,
                    new DateTimeOffset(now)
                        .ToUnixTimeSeconds()
                        .ToString(CultureInfo.InvariantCulture),
                    ClaimValueTypes.Integer64),

                new Claim(
                    CustomClaimTypes.MustChangePassword,
                    personnel.MustChangePassword
                        ? "true"
                        : "false",
                    ClaimValueTypes.Boolean)
            };

            var jwtToken = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: now,
                expires: expirationDate,
                signingCredentials: _signingCredentials);

            var token = new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);

            return new AccessTokenResult
            {
                Token = token,

                ExpirationDate = expirationDate
            };
        }

        public RefreshTokenResult GenerateRefreshToken()
        {
            var randomBytes =
                RandomNumberGenerator.GetBytes(
                    RefreshTokenByteLength);

            var token =
                Base64UrlEncoder.Encode(randomBytes);

            var tokenHash =
                HashRefreshToken(token);

            var expirationDate =
                DateTime.UtcNow.AddDays(
                    _options.RefreshTokenExpirationDays);

            return new RefreshTokenResult
            {
                Token = token,

                TokenHash = tokenHash,

                ExpirationDate = expirationDate
            };
        }

        public string HashRefreshToken(
            string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new ArgumentException(
                    "Refresh token is required.",
                    nameof(refreshToken));
            }

            if (refreshToken.Length != 86 ||
                refreshToken.Any(c =>
                    !(c >= 'A' && c <= 'Z') &&
                    !(c >= 'a' && c <= 'z') &&
                    !(c >= '0' && c <= '9') &&
                    c != '-' &&
                    c != '_'))
            {
                throw new ArgumentException(
                    "Refresh token format is invalid.",
                    nameof(refreshToken));
            }

            var tokenBytes =
                Encoding.UTF8.GetBytes(refreshToken);

            var hashBytes =
                SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }

        private void ValidateOptions()
        {
            if (string.IsNullOrWhiteSpace(_options.Issuer))
            {
                throw new InvalidOperationException(
                    "JWT Issuer is required.");
            }

            if (string.IsNullOrWhiteSpace(_options.Audience))
            {
                throw new InvalidOperationException(
                    "JWT Audience is required.");
            }

            if (string.IsNullOrWhiteSpace(_options.SecretKey))
            {
                throw new InvalidOperationException(
                    "JWT SecretKey is required.");
            }

            byte[] keyBytes;

            try
            {
                keyBytes = Convert.FromBase64String(
                    _options.SecretKey);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException(
                    "JWT SecretKey must be a valid Base64 value.");
            }

            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "JWT SecretKey must contain at least 32 bytes.");
            }

            if (_options.AccessTokenExpirationMinutes < 1 ||
                _options.AccessTokenExpirationMinutes > 60)
            {
                throw new InvalidOperationException(
                    "Access token expiration must be between " +
                    "1 and 60 minutes.");
            }

            if (_options.RefreshTokenExpirationDays < 1 ||
                _options.RefreshTokenExpirationDays > 30)
            {
                throw new InvalidOperationException(
                    "Refresh token expiration must be between " +
                    "1 and 30 days.");
            }
        }
    }
}