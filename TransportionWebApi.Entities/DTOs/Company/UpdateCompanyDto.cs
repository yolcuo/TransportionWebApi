using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Company
{
    public class UpdateCompanyDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(250, ErrorMessage = ApiValidationKeys.NameMaxLength250)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CodeRequired)]
        [MaxLength(50, ErrorMessage = ApiValidationKeys.CodeMaxLength50)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = ApiValidationKeys.TaxNoMaxLength50)]
        public string? TaxNo { get; set; }

        [MaxLength(150, ErrorMessage = ApiValidationKeys.TaxOfficeMaxLength150)]
        public string? TaxOffice { get; set; }

        [MaxLength(30, ErrorMessage = ApiValidationKeys.TelephoneMaxLength30)]
        public string? Telephone { get; set; }

        [MaxLength(254, ErrorMessage = ApiValidationKeys.EmailMaxLength254)]
        [EmailAddress(ErrorMessage = ApiValidationKeys.EmailEmail)]
        public string? Email { get; set; }

    }
}
