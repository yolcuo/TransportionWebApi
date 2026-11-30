using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class CreateTransportDto
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public TransportType TransportType { get; set; }

        [Required]
        public TransportScope TransportScope { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? InternalNote { get; set; }

        [Required]
        public SourceChannel SourceChannel { get; set; }

        public Guid? AssignedUserId { get; set; }

        public DateTime? TargetPickupDate { get; set; }

        public DateTime? TargetDeliveryDate { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public Guid CompanyAddressId { get; set; }

    }
}
