using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportOfferEmail
{
    public class ResolveTransportOfferEmailDto
    {
        [Required(ErrorMessage = ApiValidationKeys.SmtpAcceptedRequired)]
        public bool? SmtpAccepted { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.ResolutionNoteRequired)]
        [MaxLength(1000, ErrorMessage = ApiValidationKeys.ResolutionNoteMaxLength1000)]
        public string ResolutionNote { get; set; } = string.Empty;
    }
}