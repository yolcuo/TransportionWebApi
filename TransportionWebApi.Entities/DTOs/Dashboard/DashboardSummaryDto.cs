namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        // Transport Statistics

        public int TotalTransports { get; set; }

        public int NewTransports { get; set; }

        public int SentTransports { get; set; }

        public int ApprovedTransports { get; set; }

        public int InProgressTransports { get; set; }

        public int CompletedTransports { get; set; }

        public int CancelledTransports { get; set; }

        // Customer Statistics

        public int TotalCustomers { get; set; }

        public int NewCustomers { get; set; }

        // Offer Statistics

        public int TotalOffers { get; set; }

        public int DraftOffers { get; set; }

        public int SentOffers { get; set; }

        public int ApprovedOffers { get; set; }

        public int RejectedOffers { get; set; }

        public decimal? OfferConversionRate { get; set; }

        // Metadata

        public DateTime GeneratedAt { get; set; }
    }
}