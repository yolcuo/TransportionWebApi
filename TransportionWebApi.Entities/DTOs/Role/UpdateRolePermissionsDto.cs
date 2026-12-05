using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class UpdateRolePermissionsDto
    {
        [Required]
        public List<Guid>? PermissionIds { get; set; }
    }
}