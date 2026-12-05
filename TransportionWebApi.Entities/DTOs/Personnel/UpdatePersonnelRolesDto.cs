using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelRolesDto
    {
        [Required]
        [MinLength(1)]
        public List<Guid> RoleIds { get; set; } = new();
    }
}