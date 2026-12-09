using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class TransportListRequest : PaginationRequest
    {
        public Guid? CustomerId { get; set; }

        public Guid? AssignedUserId { get; set; }

        public TransportStatus? Status { get; set; }

        public TransportType? TransportType { get; set; }

        public TransportScope? TransportScope { get; set; }

        public SourceChannel? SourceChannel { get; set; }

        public DateTime? TargetPickupDateFrom { get; set; }

        public DateTime? TargetPickupDateTo { get; set; }

        public DateTime? CreatedDateFrom { get; set; }

        public DateTime? CreatedDateTo { get; set; }
    }
}