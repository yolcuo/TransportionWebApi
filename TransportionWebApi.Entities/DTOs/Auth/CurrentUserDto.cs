using TransportionWebApi.Core.Constants;
using TransportionWebApi.Entities.DTOs.Role;

namespace TransportionWebApi.Entities.DTOs.Auth
{
    public class CurrentUserDto
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string? Mail { get; set; }

        public string? Title { get; set; }

        public bool MustChangePassword { get; set; }

        public List<RoleDto> Roles { get; set; } = new();

        public List<string> Permissions { get; set; } = new();

        public string FullName =>
            $"{FirstName} {LastName}".Trim();
        public string PreferredLanguage { get; set; }
    = SupportedLanguages.Default;
    }
}