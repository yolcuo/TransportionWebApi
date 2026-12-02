using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class Transport : BaseEntity
    {
        public Guid CustomerId { get; set; }

        public string TransportNumber { get; set; } = string.Empty;

        public TransportType TransportType { get; set; }
        public TransportScope TransportScope { get; set; }

        public TransportStatus Status { get; set; }
            = TransportStatus.New;

        public string? Description { get; set; }
        public string? InternalNote { get; set; }

        public SourceChannel SourceChannel { get; set; }

        public decimal EstimatedTotalVolume { get; set; }
        public decimal EstimatedTotalWeight { get; set; }

        public Guid? AssignedUserId { get; set; }

        public DateTime? TargetPickupDate { get; set; }
        public DateTime? TargetDeliveryDate { get; set; }

        public DateTime? ActualPickupDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }

        public decimal? CalculatedAmount { get; set; }
        public decimal? OfferedAmount { get; set; }

        public CancelledReason? CancelledReason { get; set; }
        public string? CancelledReasonDetail { get; set; }
        public decimal? CompanyPickupDistanceKm { get; set; }
        public decimal? PickupDeliveryDistanceKm { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; } = null!;

        public Personnel? AssignedUser { get; set; }

        public ICollection<TransportAddress> Addresses { get; set; }
            = new List<TransportAddress>();

        public ICollection<TransportItem> Items { get; set; }
            = new List<TransportItem>();
        public ICollection<TransportAssignment> Assignments { get; set; }
    = new List<TransportAssignment>();

        public ICollection<TransportCartItem> CartItems { get; set; }
            = new List<TransportCartItem>();
        public ICollection<PriceCalculation> PriceCalculations { get; set; }
    = new List<PriceCalculation>();

        public ICollection<TransportOfferHistory> OfferHistories { get; set; }
            = new List<TransportOfferHistory>();
    }
}