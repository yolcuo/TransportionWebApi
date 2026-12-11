namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardUpcomingTransportsRequest
    {
        public int Days { get; set; } = 7;

        public int Limit { get; set; } = 20;
    }
}