using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class RoleDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public bool IsSystemRole { get; set; }
    }
}