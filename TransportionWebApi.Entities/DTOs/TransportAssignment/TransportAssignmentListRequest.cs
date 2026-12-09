using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAssignment;

public class TransportAssignmentListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public Guid? CompanyId { get; set; }

    public TransportAssignmentStatus? Status { get; set; }

    public bool? IsCurrent { get; set; }
}