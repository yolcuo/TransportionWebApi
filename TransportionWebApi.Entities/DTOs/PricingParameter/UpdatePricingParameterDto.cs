using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.PricingParameter
{
    public class UpdatePricingParameterDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportTypeRequired)]
        public TransportType TransportType { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.TransportScopeRequired)]
        public TransportScope TransportScope { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.BaseAmountRange0999999999999_99)]
        public decimal BaseAmount { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.PricePerKmRange0999999999999_99)]
        public decimal PricePerKm { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
