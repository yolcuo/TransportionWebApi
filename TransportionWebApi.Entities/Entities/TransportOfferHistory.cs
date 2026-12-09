using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class TransportOfferHistory : BaseEntity
    {
        public Guid TransportId { get; set; }
        public Guid PriceCalculationId { get; set; }

        public decimal CalculatedAmount { get; set; }

        public decimal OfferedAmount { get; set; }

        public decimal? PreviousOfferedAmount { get; set; }

        public OfferChangeReason? ChangeReason { get; set; }

        public string? ChangeReasonDetail { get; set; }

        public OfferStatus OfferStatus { get; set; }
            = OfferStatus.Draft;
        public TransportOfferDocument? Document { get; set; }

        public ICollection<TransportOfferEmail> Emails { get; set; }
            = new List<TransportOfferEmail>();

        // Navigation Property
        public Transport Transport { get; set; } = null!;
        public PriceCalculation PriceCalculation { get; set; } = null!;
    }
}