namespace TransportionWebApi.BL.Models
{
    public class OfferCartItemSnapshot
    {
        public string Name { get; set; } = string.Empty;

        public string ItemType { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }
        public string? TransactionType { get; set; }

        public string? RentalPriceType { get; set; }

        public DateTime? RentalStartDate { get; set; }

        public DateTime? RentalEndDate { get; set; }
    }
}