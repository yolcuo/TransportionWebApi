using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.PricingParameter
{
    public class PricingParameterDto : BaseDto
    {
        public TransportType TransportType { get; set; }

        public TransportScope TransportScope { get; set; }

        public decimal BaseAmount { get; set; }

        public decimal PricePerKm { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime? ValidUntil { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
