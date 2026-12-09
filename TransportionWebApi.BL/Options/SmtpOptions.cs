namespace TransportionWebApi.BL.Options
{
    public class SmtpOptions
    {
        public const string SectionName = "Smtp";

        public bool Enabled { get; set; }

        public string Host { get; set; } = string.Empty;

        public int Port { get; set; } = 587;

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string SenderEmail { get; set; } = string.Empty;

        public string SenderName { get; set; } = string.Empty;

        public bool UseImplicitTls { get; set; } = false;

        public int TimeoutSeconds { get; set; } = 30;
    }
}