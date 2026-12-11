using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Dashboard
{
    public class DashboardUpcomingTransportDto
    {
        public Guid TransportId { get; set; }

        public string TransportNumber { get; set; } = string.Empty;

        public Guid CustomerId { get; set; }

        public string CustomerDisplayName { get; set; } = string.Empty;

        public Guid? AssignedUserId { get; set; }

        public string? AssignedUserName { get; set; }

        public string? CompanyName { get; set; }

        public TransportType TransportType { get; set; }

        public TransportScope TransportScope { get; set; }

        public TransportStatus Status { get; set; }

        public DateTime? TargetPickupDate { get; set; }

        public DateTime? TargetDeliveryDate { get; set; }

        public bool IsOverdue { get; set; }
    }
}