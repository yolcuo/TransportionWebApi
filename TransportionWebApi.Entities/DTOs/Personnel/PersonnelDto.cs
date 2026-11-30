using TransportionWebApi.Entities.DTOs.Common;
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

        public Guid RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";
    }
}