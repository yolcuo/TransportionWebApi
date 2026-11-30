using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Company
{
    public class UpdateCompanyDto
    {
        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? TaxNo { get; set; }

        [MaxLength(150)]
        public string? TaxOffice { get; set; }

        [MaxLength(30)]
        public string? Telephone { get; set; }

        [MaxLength(254)]
        [EmailAddress]
        public string? Email { get; set; }

    }
}
