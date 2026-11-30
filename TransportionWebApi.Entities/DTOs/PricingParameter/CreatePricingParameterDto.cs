using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.PricingParameter
{
    public class CreatePricingParameterDto
    {
        [Required]
        public TransportType TransportType { get; set; }

        [Required]
        public TransportScope TransportScope { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal BaseAmount { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal PricePerKm { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
