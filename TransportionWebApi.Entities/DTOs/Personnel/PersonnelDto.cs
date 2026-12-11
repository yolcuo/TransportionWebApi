using TransportionWebApi.Core.Constants;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class PersonnelDto : BaseDto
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

        public string? Username { get; set; }

        public bool IsActive { get; set; }

        public bool HasLoginAccount { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public int FailedLoginCount { get; set; }

        public DateTime? LockoutEndDate { get; set; }

        public bool MustChangePassword { get; set; }

        public DateTime? PasswordChangedDate { get; set; }

        public List<RoleDto> Roles { get; set; } = new();

        public string FullName =>
            $"{FirstName} {LastName}".Trim();
        public string PreferredLanguage { get; set; }
    = SupportedLanguages.Default;
    }
}