using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Transport
{
    public class CreateTransportDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CustomerIdRequired)]
        public Guid CustomerId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.TransportTypeRequired)]
        public TransportType TransportType { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.TransportScopeRequired)]
        public TransportScope TransportScope { get; set; }

        [MaxLength(2000, ErrorMessage = ApiValidationKeys.DescriptionMaxLength2000)]
        public string? Description { get; set; }

        [MaxLength(2000, ErrorMessage = ApiValidationKeys.InternalNoteMaxLength2000)]
        public string? InternalNote { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.SourceChannelRequired)]
        public SourceChannel SourceChannel { get; set; }

        public Guid? AssignedUserId { get; set; }

        public DateTime? TargetPickupDate { get; set; }

        public DateTime? TargetDeliveryDate { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.CompanyIdRequired)]
        public Guid CompanyId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.CompanyAddressIdRequired)]
        public Guid CompanyAddressId { get; set; }

    }
}
