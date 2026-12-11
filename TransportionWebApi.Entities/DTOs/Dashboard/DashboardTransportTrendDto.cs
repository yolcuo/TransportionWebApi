namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardTransportTrendDto
    {
        public DateOnly Date { get; set; }

        public int TotalTransports { get; set; }

        public int NewTransports { get; set; }

        public int SentTransports { get; set; }

        public int ApprovedTransports { get; set; }

        public int InProgressTransports { get; set; }

        public int CompletedTransports { get; set; }

        public int CancelledTransports { get; set; }
    }
}