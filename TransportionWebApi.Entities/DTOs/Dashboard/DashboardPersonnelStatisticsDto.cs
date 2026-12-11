namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardPersonnelStatisticsDto
    {
        public Guid PersonnelId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int TotalTransports { get; set; }

        public int ActiveTransports { get; set; }

        public int NewTransports { get; set; }

        public int SentTransports { get; set; }

        public int ApprovedTransports { get; set; }

        public int InProgressTransports { get; set; }

        public int CompletedTransports { get; set; }

        public int CancelledTransports { get; set; }

        public decimal? CompletionRate { get; set; }
    }
}