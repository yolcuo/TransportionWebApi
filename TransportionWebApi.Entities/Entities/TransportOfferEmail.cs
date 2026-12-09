using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class TransportOfferEmail : BaseEntity
    {
        public Guid TransportOfferHistoryId { get; set; }

        public string RecipientEmail { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public OfferEmailStatus Status { get; set; }
            = OfferEmailStatus.Pending;

        public DateTime? SentDate { get; set; }

        public string? ErrorMessage { get; set; }

        // Navigation Properties

        public TransportOfferHistory TransportOfferHistory
        { get; set; } = null!;

        public DateTime? ResolvedDate { get; set; }

        public Guid? ResolvedBy { get; set; }

        public string? ResolutionNote { get; set; }
    }
}