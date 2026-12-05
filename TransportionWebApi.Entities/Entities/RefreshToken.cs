namespace TransportionWebApi.Entities.Entities
{
    public class RefreshToken : BaseEntity
    {
        public Guid PersonnelId { get; set; }

        public Guid SessionId { get; set; }

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpirationDate { get; set; }

        public DateTime? RevokedDate { get; set; }

        public Guid? ReplacedByTokenId { get; set; }

        public string? CreatedByIp { get; set; }

        public string? RevokedByIp { get; set; }

        public string? UserAgent { get; set; }

        // Navigation Properties
        public Personnel Personnel { get; set; } = null!;

        public RefreshToken? ReplacedByToken { get; set; }
    }
}