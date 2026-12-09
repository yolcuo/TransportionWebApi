using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory
{
    public class TransportOfferHistoryDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public decimal CalculatedAmount { get; set; }

        public decimal OfferedAmount { get; set; }

        public decimal? PreviousOfferedAmount { get; set; }

        public OfferChangeReason? ChangeReason { get; set; }

        public string? ChangeReasonDetail { get; set; }

        public OfferStatus OfferStatus { get; set; }

        public Guid PriceCalculationId { get; set; }
        public bool HasPdf { get; set; }

    }
}
