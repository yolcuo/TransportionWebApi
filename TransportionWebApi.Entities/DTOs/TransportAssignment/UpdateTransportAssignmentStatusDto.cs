using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAssignment
{
    public class UpdateTransportAssignmentStatusDto
    {
        [Required]
        public TransportAssignmentStatus Status { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

    }
}
