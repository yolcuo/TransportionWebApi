using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferEmail
{
    public class TransportOfferEmailDto : BaseDto
    {
        public Guid TransportOfferHistoryId { get; set; }

        public string RecipientEmail { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public OfferEmailStatus Status { get; set; }

        public DateTime? SentDate { get; set; }

        public string? ErrorMessage { get; set; }
        public DateTime? ResolvedDate { get; set; }

        public Guid? ResolvedBy { get; set; }

        public string? ResolutionNote { get; set; }
    }
}