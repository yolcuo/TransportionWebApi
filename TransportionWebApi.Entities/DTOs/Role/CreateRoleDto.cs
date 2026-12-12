using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class CreateRoleDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.NameMaxLength100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CodeRequired)]
        [MaxLength(50, ErrorMessage = ApiValidationKeys.CodeMaxLength50)]
        [RegularExpression("^[A-Za-z0-9_]+$", ErrorMessage = ApiValidationKeys.CodeRoleCodeFormat)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = ApiValidationKeys.DescriptionMaxLength500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}