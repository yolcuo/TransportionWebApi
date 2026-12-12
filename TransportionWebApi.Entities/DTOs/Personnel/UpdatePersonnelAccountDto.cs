using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelAccountDto
    {
        [Required(ErrorMessage = ApiValidationKeys.UsernameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.UsernameMaxLength100)]
        public string Username { get; set; } = string.Empty;

        [MinLength(8, ErrorMessage = ApiValidationKeys.PasswordMinLength8)]
        [MaxLength(72, ErrorMessage = ApiValidationKeys.PasswordMaxLength72)]
        public string? Password { get; set; }
    }
}