namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardSummaryRequest
    {
        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }
    }
}