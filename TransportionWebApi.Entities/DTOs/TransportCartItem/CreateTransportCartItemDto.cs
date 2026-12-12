using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportCartItem
{
    public class CreateTransportCartItemDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.ItemTypeRequired)]
        public CartItemType ItemType { get; set; }

        public Guid? ProductId { get; set; }

        public Guid? ServiceId { get; set; }

        public TransactionType? TransactionType { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.QuantityRange0999999999999_99)]
        public decimal Quantity { get; set; } = 1;

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.DescriptionMaxLength1000)]
        public string? Description { get; set; }

        public DateTime? RentalStartDate { get; set; }

        public DateTime? RentalEndDate { get; set; }

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.ItemNoteMaxLength1000)]
        public string? ItemNote { get; set; }

        [MaxLength(200, ErrorMessage = ApiValidationKeys.NameMaxLength200)]
        public string? Name { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.UnitPriceRange0999999999999_99)]
        public decimal? UnitPrice { get; set; }

    }
}
