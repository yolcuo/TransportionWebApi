using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportOfferEmail
{
    public class SendTransportOfferEmailDto
    {
        [Required(ErrorMessage = ApiValidationKeys.RecipientEmailRequired)]
        [EmailAddress(ErrorMessage = ApiValidationKeys.RecipientEmailEmail)]
        [MaxLength(254, ErrorMessage = ApiValidationKeys.RecipientEmailMaxLength254)]
        public string RecipientEmail { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = ApiValidationKeys.SubjectMaxLength500)]
        public string? Subject { get; set; }

        [MaxLength(10000, ErrorMessage = ApiValidationKeys.BodyMaxLength10000)]
        public string? Body { get; set; }
        public Guid RequestId { get; set; }
    }
}