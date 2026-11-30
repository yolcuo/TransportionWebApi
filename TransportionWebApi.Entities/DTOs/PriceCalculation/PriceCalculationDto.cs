using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.PriceCalculation
{
    public class PriceCalculationDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public Guid CompanyId { get; set; }

        public Guid CompanyAddressId { get; set; }

        public Guid PricingParameterId { get; set; }

        public decimal CompanyPickupDistanceKm { get; set; }

        public decimal PickupDeliveryDistanceKm { get; set; }

        public decimal TotalDistanceKm { get; set; }

        public decimal BaseAmount { get; set; }

        public decimal PricePerKm { get; set; }

        public decimal DistanceAmount { get; set; }

        public decimal PickupAddressAmount { get; set; }

        public decimal DeliveryAddressAmount { get; set; }

        public decimal TransportItemsAmount { get; set; }

        public decimal AssemblyAmount { get; set; }

        public decimal DisassemblyAmount { get; set; }

        public decimal ProductsAmount { get; set; }

        public decimal ServicesAmount { get; set; }

        public decimal AdditionalFeesAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public int CalculationVersion { get; set; }

        public bool IsCurrent { get; set; }

        public Guid AddressPricingParameterId { get; set; }

    }
}
