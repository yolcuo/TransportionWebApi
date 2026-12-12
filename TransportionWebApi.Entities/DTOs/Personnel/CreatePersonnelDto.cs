using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class CreatePersonnelDto
    {
        [Required(ErrorMessage = ApiValidationKeys.FirstNameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.FirstNameMaxLength100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.LastNameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.LastNameMaxLength100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = ApiValidationKeys.GovernmentIdMaxLength50)]
        public string? GovernmentId { get; set; }

        [MaxLength(50, ErrorMessage = ApiValidationKeys.PassportNoMaxLength50)]
        public string? PassportNo { get; set; }

        public Gender? Gender { get; set; }

        public DateTime? BirthDay { get; set; }

        [MaxLength(10, ErrorMessage = ApiValidationKeys.DialCodeMaxLength10)]
        public string? DialCode { get; set; }

        [MaxLength(30, ErrorMessage = ApiValidationKeys.TelephoneMaxLength30)]
        public string? Telephone { get; set; }

        [EmailAddress(ErrorMessage = ApiValidationKeys.MailEmail)]
        [MaxLength(254, ErrorMessage = ApiValidationKeys.MailMaxLength254)]
        public string? Mail { get; set; }

        [MaxLength(100, ErrorMessage = ApiValidationKeys.TitleMaxLength100)]
        public string? Title { get; set; }

        [MaxLength(100, ErrorMessage = ApiValidationKeys.UsernameMaxLength100)]
        public string? Username { get; set; }

        [MinLength(8, ErrorMessage = ApiValidationKeys.PasswordMinLength8)]
        [MaxLength(72, ErrorMessage = ApiValidationKeys.PasswordMaxLength72)]
        public string? Password { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.RoleIdsRequired)]
        [MinLength(1, ErrorMessage = ApiValidationKeys.RoleIdsMinItems1)]
        public List<Guid> RoleIds { get; set; } = new();

        public bool IsActive { get; set; } = true;
    }
}