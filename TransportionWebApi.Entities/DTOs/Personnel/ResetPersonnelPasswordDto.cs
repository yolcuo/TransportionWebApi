using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class ResetPersonnelPasswordDto
    {
        [Required]
        [MinLength(8)]
        [MaxLength(72)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}