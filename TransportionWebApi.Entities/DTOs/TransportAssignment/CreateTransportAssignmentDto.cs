using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportAssignment
{
    public class CreateTransportAssignmentDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.CompanyIdRequired)]
        public Guid CompanyId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.CompanyAddressIdRequired)]
        public Guid CompanyAddressId { get; set; }

        [MaxLength(2000, ErrorMessage = ApiValidationKeys.DescriptionMaxLength2000)]
        public string? Description { get; set; }

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.ChangeReasonMaxLength1000)]
        public string? ChangeReason { get; set; }

    }
}
