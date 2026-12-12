using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = ApiValidationKeys.UsernameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.UsernameMaxLength100)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.PasswordRequired)]
        [MaxLength(72, ErrorMessage = ApiValidationKeys.PasswordMaxLength72)]
        public string Password { get; set; } = string.Empty;
    }
}