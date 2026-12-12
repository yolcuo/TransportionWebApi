using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.AddressPricingParameter
{
    public class UpdateAddressPricingParameterDto
    {
        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.FloorPricePerFloorRange0999999999999_99)]
        public decimal FloorPricePerFloor { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.WalkingPricePerMeterRange0999999999999_99)]
        public decimal WalkingPricePerMeter { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.NoParkingAreaFeeRange0999999999999_99)]
        public decimal NoParkingAreaFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.ParkingPermitFeeRange0999999999999_99)]
        public decimal ParkingPermitFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.ExternalLiftFeeRange0999999999999_99)]
        public decimal ExternalLiftFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.StreetClosureFeeRange0999999999999_99)]
        public decimal StreetClosureFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.StreetClosurePermitFeeRange0999999999999_99)]
        public decimal StreetClosurePermitFee { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

    }
}
