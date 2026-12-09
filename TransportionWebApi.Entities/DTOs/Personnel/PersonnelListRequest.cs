using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.Personnel;

public class PersonnelListRequest : PaginationRequest
{
    public Guid? RoleId { get; set; }

    public bool? IsActive { get; set; }

    public bool? MustChangePassword { get; set; }
}