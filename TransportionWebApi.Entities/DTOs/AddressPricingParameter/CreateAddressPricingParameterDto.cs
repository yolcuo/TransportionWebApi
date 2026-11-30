using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.AddressPricingParameter
{
    public class CreateAddressPricingParameterDto
    {
        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal FloorPricePerFloor { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal WalkingPricePerMeter { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal NoParkingAreaFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal ParkingPermitFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal ExternalLiftFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal StreetClosureFee { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99")]
        public decimal StreetClosurePermitFee { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

    }
}
