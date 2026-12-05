namespace TransportionWebApi.API.Options
{
    public class AuthCookieOptions
    {
        public const string SectionName = "AuthCookie";

        public string Name { get; set; } =
            "__Secure-TransportionRefreshToken";

        public string Path { get; set; } =
            "/api/Auth";
    }
}