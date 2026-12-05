using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class UpdateRoleDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public bool? IsActive { get; set; }
    }
}