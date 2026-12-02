using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory
{
    public class CreateTransportOfferHistoryDto
    {
        [Required]
        public Guid TransportId { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal OfferedAmount { get; set; }

        public OfferChangeReason? ChangeReason { get; set; }

        [MaxLength(1000)]
        public string? ChangeReasonDetail { get; set; }

    }
}
