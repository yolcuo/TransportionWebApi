namespace TransportionWebApi.BL.Options
{
    public class OfferPdfOptions
    {
        public const string SectionName = "OfferPdf";

        public string IssuerName { get; set; } = string.Empty;

        public string IssuerAddress { get; set; } = string.Empty;

        public string? IssuerPhone { get; set; }

        public string? IssuerEmail { get; set; }

        public string? IssuerWebsite { get; set; }

        public string LanguageCode { get; set; } = "de-DE";
    }
}