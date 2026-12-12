using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelDto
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
    }
}