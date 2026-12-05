namespace TransportionWebApi.BL.Options
{
    public class AdminSeedOptions
    {
        public const string SectionName = "AdminSeed";

        public bool Enabled { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}