using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.TransportOfferDocument
{
    public class TransportOfferDocumentDto : BaseDto
    {
        public Guid TransportOfferHistoryId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string LanguageCode { get; set; } = string.Empty;

        public int SnapshotVersion { get; set; }

        public long FileSize { get; set; }

        public string ContentType { get; set; } = "application/pdf";
    }
}