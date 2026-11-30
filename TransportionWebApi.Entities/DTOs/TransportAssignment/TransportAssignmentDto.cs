using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAssignment
{
    public class TransportAssignmentDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public Guid CompanyId { get; set; }

        public Guid CompanyAddressId { get; set; }

        public TransportAssignmentStatus Status { get; set; }

        public DateTime AssignedDate { get; set; }

        public DateTime? ResponseDate { get; set; }

        public string? Description { get; set; }

        public bool IsCurrent { get; set; }

        public string? ChangeReason { get; set; }

        public DateTime? UnassignedDate { get; set; }

        public string CompanyName { get; set; } = string.Empty;

    }
}
