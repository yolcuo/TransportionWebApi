namespace TransportionWebApi.API.Options
{
    public class AuthRequestSecurityOptions
    {
        public const string SectionName =
            "AuthRequestSecurity";

        public string[] AllowedOrigins { get; set; } =
            Array.Empty<string>();
    }
}