namespace TransportionWebApi.BL.Models
{
    public class OfferSnapshot
    {
        public int Version { get; set; } = 1;

        public Guid OfferId { get; set; }

        public Guid TransportId { get; set; }

        public Guid PriceCalculationId { get; set; }

        public DateTime OfferDate { get; set; }

        public string LanguageCode { get; set; } = "de-DE";

        // Offer issuer

        public string IssuerName { get; set; } = string.Empty;

        public string IssuerAddress { get; set; } = string.Empty;

        public string? IssuerPhone { get; set; }

        public string? IssuerEmail { get; set; }

        public string? IssuerWebsite { get; set; }

        // Customer

        public string CustomerName { get; set; } = string.Empty;

        public string? CustomerCompanyName { get; set; }

        public string? CustomerEmail { get; set; }

        public string? CustomerPhone { get; set; }

        // Transport

        public string TransportType { get; set; } = string.Empty;

        public string TransportScope { get; set; } = string.Empty;

        public DateTime? TargetPickupDate { get; set; }

        public DateTime? TargetDeliveryDate { get; set; }
        public string TransportNumber { get; set; } = string.Empty;

        // Assigned Company

        public string CompanyName { get; set; } = string.Empty;

        // Distance

        public decimal CompanyPickupDistanceKm { get; set; }

        public decimal PickupDeliveryDistanceKm { get; set; }

        public decimal TotalDistanceKm { get; set; }

        // Addresses

        public OfferAddressSnapshot PickupAddress { get; set; }
            = new();

        public OfferAddressSnapshot DeliveryAddress { get; set; }
            = new();

        // Items and Cart

        public List<OfferItemSnapshot> Items { get; set; }
            = new();

        public List<OfferCartItemSnapshot> CartItems { get; set; }
            = new();

        // Pricing

        public decimal BaseAmount { get; set; }

        public decimal DistanceAmount { get; set; }

        public decimal PickupAddressAmount { get; set; }

        public decimal DeliveryAddressAmount { get; set; }

        public decimal TransportItemsAmount { get; set; }

        public decimal AssemblyAmount { get; set; }

        public decimal DisassemblyAmount { get; set; }

        public decimal ProductsAmount { get; set; }

        public decimal ServicesAmount { get; set; }

        public decimal AdditionalFeesAmount { get; set; }

        public decimal CalculatedAmount { get; set; }

        public decimal OfferedAmount { get; set; }

        public string Currency { get; set; } = "EUR";

        public bool IsVatIncluded { get; set; } = true;
    }
}