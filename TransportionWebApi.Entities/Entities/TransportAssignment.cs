using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class TransportAssignment : BaseEntity
    {
        public Guid TransportId { get; set; }

        public Guid CompanyId { get; set; }
        public Guid CompanyAddressId { get; set; }

        public TransportAssignmentStatus Status { get; set; }
            = TransportAssignmentStatus.Assigned;

        public DateTime AssignedDate { get; set; }
            = DateTime.UtcNow;

        public DateTime? ResponseDate { get; set; }

        public string? Description { get; set; }

        public bool IsCurrent { get; set; } = true;

        public string? ChangeReason { get; set; }
        public DateTime? UnassignedDate { get; set; }

        // Navigation Properties
        public Transport Transport { get; set; } = null!;
        public Company Company { get; set; } = null!;
        public CompanyAddress CompanyAddress { get; set; } = null!;
    }
}