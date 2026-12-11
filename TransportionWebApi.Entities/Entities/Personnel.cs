using TransportionWebApi.Core.Constants;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class Personnel : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? GovernmentId { get; set; }
        public string? PassportNo { get; set; }
        public Gender? Gender { get; set; }
        public DateTime? BirthDay { get; set; }

        public string? DialCode { get; set; }
        public string? Telephone { get; set; }
        public string? Mail { get; set; }
        public string? Title { get; set; }

        // Authentication
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime? LastLoginDate { get; set; }
        public int FailedLoginCount { get; set; } = 0;
        public DateTime? LockoutEndDate { get; set; }

        public bool MustChangePassword { get; set; } = true;
        public DateTime? PasswordChangedDate { get; set; }
        public string PreferredLanguage { get; set; }
    = SupportedLanguages.Default;

        // Navigation Properties
        public ICollection<PersonnelRole> PersonnelRoles { get; set; }
            = new List<PersonnelRole>();

        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();
    }
}