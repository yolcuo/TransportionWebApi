using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class CreateRoleDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [RegularExpression("^[A-Za-z0-9_]+$")]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}