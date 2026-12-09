using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.Role;

public class RoleListRequest : PaginationRequest
{
    public bool? IsActive { get; set; }

    public bool? IsSystemRole { get; set; }
}