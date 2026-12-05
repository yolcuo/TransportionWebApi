using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelAccountDto
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [MinLength(8)]
        [MaxLength(72)]
        public string? Password { get; set; }
    }
}