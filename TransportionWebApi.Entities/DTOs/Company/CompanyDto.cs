using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.Company
{
    public class CompanyDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? TaxNo { get; set; }

        public string? TaxOffice { get; set; }

        public string? Telephone { get; set; }

        public string? Email { get; set; }

    }
}
