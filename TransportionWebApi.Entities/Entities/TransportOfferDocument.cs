namespace TransportionWebApi.Entities.Entities
{
    public class TransportOfferDocument : BaseEntity
    {
        public Guid TransportOfferHistoryId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public byte[] PdfContent { get; set; } =
            Array.Empty<byte>();

        public string SnapshotJson { get; set; } = string.Empty;

        public int SnapshotVersion { get; set; } = 1;

        public string LanguageCode { get; set; } = "de-DE";

        // Navigation Properties

        public TransportOfferHistory TransportOfferHistory
        { get; set; } = null!;
    }
}