using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelDto
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? GovernmentId { get; set; }

        [MaxLength(50)]
        public string? PassportNo { get; set; }

        public Gender? Gender { get; set; }

        public DateTime? BirthDay { get; set; }

        [MaxLength(10)]
        public string? DialCode { get; set; }

        [MaxLength(30)]
        public string? Telephone { get; set; }

        [EmailAddress]
        [MaxLength(254)]
        public string? Mail { get; set; }

        [MaxLength(100)]
        public string? Title { get; set; }

        [Required]
        public Guid RoleId { get; set; }
    }
}