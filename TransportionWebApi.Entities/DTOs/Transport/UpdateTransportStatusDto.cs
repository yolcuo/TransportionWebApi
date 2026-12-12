using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class UpdateTransportStatusDto
    {
        [Required(ErrorMessage = ApiValidationKeys.StatusRequired)]
        public TransportStatus Status { get; set; }

        public CancelledReason? CancelledReason { get; set; }

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.CancelledReasonDetailMaxLength1000)]
        public string? CancelledReasonDetail { get; set; }

    }
}
