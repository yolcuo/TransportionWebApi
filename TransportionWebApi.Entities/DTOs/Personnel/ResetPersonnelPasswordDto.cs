using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class ResetPersonnelPasswordDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NewPasswordRequired)]
        [MinLength(8, ErrorMessage = ApiValidationKeys.NewPasswordMinLength8)]
        [MaxLength(72, ErrorMessage = ApiValidationKeys.NewPasswordMaxLength72)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.ConfirmPasswordRequired)]
        [Compare(nameof(NewPassword), ErrorMessage = ApiValidationKeys.ConfirmPasswordCompare)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}