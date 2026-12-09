using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportOfferEmail
{
    public class ResolveTransportOfferEmailDto
    {
        [Required]
        public bool? SmtpAccepted { get; set; }

        [Required]
        [MaxLength(1000)]
        public string ResolutionNote { get; set; } = string.Empty;
    }
}