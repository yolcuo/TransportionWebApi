using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.CompanyAddress
{
    public class CreateCompanyAddressDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CompanyIdRequired)]
        public Guid CompanyId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.AddressTitleRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.AddressTitleMaxLength100)]
        public string AddressTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CountryIdRequired)]
        public Guid CountryId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.CityIdRequired)]
        public Guid CityId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.PostalCodeIdRequired)]
        public Guid PostalCodeId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.StreetRequired)]
        [MaxLength(250, ErrorMessage = ApiValidationKeys.StreetMaxLength250)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.HouseNumberRequired)]
        [MaxLength(30, ErrorMessage = ApiValidationKeys.HouseNumberMaxLength30)]
        public string HouseNumber { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = ApiValidationKeys.AddressDetailMaxLength500)]
        public string? AddressDetail { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

    }
}
