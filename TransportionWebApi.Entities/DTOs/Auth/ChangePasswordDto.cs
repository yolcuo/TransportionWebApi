using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required]
        [MaxLength(72)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(72)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}