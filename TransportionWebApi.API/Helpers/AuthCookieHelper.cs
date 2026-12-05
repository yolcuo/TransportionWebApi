using Microsoft.Extensions.Options;
using TransportionWebApi.API.Options;

namespace TransportionWebApi.API.Helpers
{
    public class AuthCookieHelper
    {
        private readonly AuthCookieOptions _options;

        public AuthCookieHelper(
            IOptions<AuthCookieOptions> options)
        {
            _options = options.Value;
        }

        public void SetRefreshToken(
            HttpResponse response,
            string refreshToken,
            DateTime expirationDate)
        {
            var cookieOptions = CreateCookieOptions();

            cookieOptions.Expires =
                new DateTimeOffset(
                    DateTime.SpecifyKind(
                        expirationDate,
                        DateTimeKind.Utc));

            response.Cookies.Append(
                _options.Name,
                refreshToken,
                cookieOptions);
        }

        public string? GetRefreshToken(
            HttpRequest request)
        {
            if (request.Cookies.TryGetValue(
                _options.Name,
                out var refreshToken))
            {
                return refreshToken;
            }

            return null;
        }

        public void DeleteRefreshToken(
            HttpResponse response)
        {
            response.Cookies.Delete(
                _options.Name,
                CreateCookieOptions());
        }

        private CookieOptions CreateCookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,

                Secure = true,

                SameSite = SameSiteMode.Strict,

                Path = _options.Path,

                IsEssential = true
            };
        }
    }
}