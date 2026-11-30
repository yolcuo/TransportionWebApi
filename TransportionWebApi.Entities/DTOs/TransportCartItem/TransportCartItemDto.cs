using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportCartItem
{
    public class TransportCartItemDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public CartItemType ItemType { get; set; }

        public Guid? ProductId { get; set; }

        public Guid? ServiceId { get; set; }

        public TransactionType? TransactionType { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Description { get; set; }

        public DateTime? RentalStartDate { get; set; }

        public DateTime? RentalEndDate { get; set; }

        public string? ItemNote { get; set; }

        public RentalPriceType? RentalPriceType { get; set; }

        public ServicePricingType? ServicePricingType { get; set; }

    }
}
