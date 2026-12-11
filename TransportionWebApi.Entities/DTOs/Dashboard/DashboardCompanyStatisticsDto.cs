namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardCompanyStatisticsDto
    {
        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string CompanyCode { get; set; } = string.Empty;

        public int TotalTransports { get; set; }

        public int NewTransports { get; set; }

        public int SentTransports { get; set; }

        public int ApprovedTransports { get; set; }

        public int InProgressTransports { get; set; }

        public int CompletedTransports { get; set; }

        public int CancelledTransports { get; set; }

        public decimal? CompletionRate { get; set; }
    }
}