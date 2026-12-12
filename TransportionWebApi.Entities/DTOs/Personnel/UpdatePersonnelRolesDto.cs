using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelRolesDto
    {
        [Required(ErrorMessage = ApiValidationKeys.RoleIdsRequired)]
        [MinLength(1, ErrorMessage = ApiValidationKeys.RoleIdsMinItems1)]
        public List<Guid> RoleIds { get; set; } = new();
    }
}