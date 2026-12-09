using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportOfferEmail
{
    public class SendTransportOfferEmailDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string RecipientEmail { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Subject { get; set; }

        [MaxLength(10000)]
        public string? Body { get; set; }
        public Guid RequestId { get; set; }
    }
}