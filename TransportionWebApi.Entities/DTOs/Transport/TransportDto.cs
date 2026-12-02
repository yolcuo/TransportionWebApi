using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class TransportDto : BaseDto
    {
        public Guid CustomerId { get; set; }

        public string TransportNumber { get; set; } = string.Empty;

        public TransportType TransportType { get; set; }

        public TransportScope TransportScope { get; set; }

        public TransportStatus Status { get; set; }

        public string? Description { get; set; }

        public string? InternalNote { get; set; }

        public SourceChannel SourceChannel { get; set; }

        public decimal EstimatedTotalVolume { get; set; }

        public decimal EstimatedTotalWeight { get; set; }

        public Guid? AssignedUserId { get; set; }

        public DateTime? TargetPickupDate { get; set; }

        public DateTime? TargetDeliveryDate { get; set; }

        public DateTime? ActualPickupDate { get; set; }

        public DateTime? ActualDeliveryDate { get; set; }

        public decimal? CalculatedAmount { get; set; }

        public decimal? OfferedAmount { get; set; }

        public CancelledReason? CancelledReason { get; set; }

        public string? CancelledReasonDetail { get; set; }

        public string CustomerDisplayName { get; set; } = string.Empty;

        public string? AssignedUserName { get; set; }

        public decimal? CompanyPickupDistanceKm { get; set; }

        public decimal? PickupDeliveryDistanceKm { get; set; }

        public decimal? TotalDistanceKm =>
            CompanyPickupDistanceKm.HasValue &&
            PickupDeliveryDistanceKm.HasValue
                ? CompanyPickupDistanceKm.Value +
                  PickupDeliveryDistanceKm.Value
                : null;
    }
}
