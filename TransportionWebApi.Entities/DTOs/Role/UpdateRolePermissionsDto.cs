using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Role
{
    public class UpdateRolePermissionsDto
    {
        [Required(ErrorMessage = ApiValidationKeys.PermissionIdsRequired)]
        public List<Guid>? PermissionIds { get; set; }
    }
}