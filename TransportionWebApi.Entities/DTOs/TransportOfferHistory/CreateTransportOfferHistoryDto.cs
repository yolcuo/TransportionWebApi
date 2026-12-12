using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory
{
    public class CreateTransportOfferHistoryDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.OfferedAmountRange0999999999999_99)]
        public decimal OfferedAmount { get; set; }

        public OfferChangeReason? ChangeReason { get; set; }

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.ChangeReasonDetailMaxLength1000)]
        public string? ChangeReasonDetail { get; set; }

    }
}
