using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportCartItem
{
    public class UpdateTransportCartItemDto
    {
        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Quantity { get; set; } = 1;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime? RentalStartDate { get; set; }

        public DateTime? RentalEndDate { get; set; }

        [MaxLength(1000)]
        public string? ItemNote { get; set; }

        [MaxLength(200)]
        public string? Name { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal? UnitPrice { get; set; }

    }
}
