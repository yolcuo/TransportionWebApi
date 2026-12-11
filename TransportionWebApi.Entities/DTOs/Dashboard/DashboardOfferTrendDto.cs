namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardOfferTrendDto
    {
        public DateOnly Date { get; set; }

        public int TotalOffers { get; set; }

        public int DraftOffers { get; set; }

        public int SentOffers { get; set; }

        public int ApprovedOffers { get; set; }

        public int RejectedOffers { get; set; }

        public decimal? ConversionRate { get; set; }
    }
}