using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.CustomerAddress
{
    public class CreateCustomerAddressDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CustomerIdRequired)]
        public Guid CustomerId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.AddressTitleRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.AddressTitleMaxLength100)]
        public string AddressTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.AddressTypeRequired)]
        public AddressType AddressType { get; set; }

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

        public int? FloorNumber { get; set; }

        [MaxLength(500, ErrorMessage = ApiValidationKeys.AddressDetailMaxLength500)]
        public string? AddressDetail { get; set; }

        public bool IsDefault { get; set; }

        public bool IsBillingAddress { get; set; }

    }
}
