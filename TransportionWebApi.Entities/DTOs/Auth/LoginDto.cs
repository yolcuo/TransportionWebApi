using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(72)]
        public string Password { get; set; } = string.Empty;
    }
}