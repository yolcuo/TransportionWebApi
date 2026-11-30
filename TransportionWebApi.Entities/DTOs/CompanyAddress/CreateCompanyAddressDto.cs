using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.CompanyAddress
{
    public class CreateCompanyAddressDto
    {
        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AddressTitle { get; set; } = string.Empty;

        [Required]
        public Guid CountryId { get; set; }

        [Required]
        public Guid CityId { get; set; }

        [Required]
        public Guid PostalCodeId { get; set; }

        [Required]
        [MaxLength(250)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string HouseNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? AddressDetail { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

    }
}
