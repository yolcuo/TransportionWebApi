using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.AddressPricingParameter
{
    public class AddressPricingParameterDto : BaseDto
    {
        public decimal FloorPricePerFloor { get; set; }

        public decimal WalkingPricePerMeter { get; set; }

        public decimal NoParkingAreaFee { get; set; }

        public decimal ParkingPermitFee { get; set; }

        public decimal ExternalLiftFee { get; set; }

        public decimal StreetClosureFee { get; set; }

        public decimal StreetClosurePermitFee { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

    }
}
