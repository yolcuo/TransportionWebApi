namespace TransportionWebApi.BL.Options
{
    public class OsrmOptions
    {
        public string BaseUrl { get; set; } =
            "https://router.project-osrm.org/";

        public string Profile { get; set; } = "driving";

        public int TimeoutSeconds { get; set; } = 30;
    }
}