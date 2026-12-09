namespace TransportionWebApi.BL.Models
{
    public class EmailMessage
    {
        public string RecipientEmail { get; set; } = string.Empty;

        public string? RecipientName { get; set; }

        public string Subject { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public bool IsHtml { get; set; } = false;

        public List<EmailAttachment> Attachments { get; set; }
            = new();
    }
}