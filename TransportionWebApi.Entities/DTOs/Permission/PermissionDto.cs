using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.Permission
{
    public class PermissionDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}