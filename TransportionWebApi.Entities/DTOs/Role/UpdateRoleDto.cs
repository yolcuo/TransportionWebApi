using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class UpdateRoleDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.NameMaxLength100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = ApiValidationKeys.DescriptionMaxLength500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.IsActiveRequired)]
        public bool? IsActive { get; set; }
    }
}