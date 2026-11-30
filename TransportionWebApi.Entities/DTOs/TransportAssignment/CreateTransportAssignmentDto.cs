using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportAssignment
{
    public class CreateTransportAssignmentDto
    {
        [Required]
        public Guid TransportId { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public Guid CompanyAddressId { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        public string? ChangeReason { get; set; }

    }
}
