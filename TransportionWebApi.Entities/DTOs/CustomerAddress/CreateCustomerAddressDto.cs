using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.CustomerAddress
{
    public class CreateCustomerAddressDto
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AddressTitle { get; set; } = string.Empty;

        [Required]
        public AddressType AddressType { get; set; }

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

        public int? FloorNumber { get; set; }

        [MaxLength(500)]
        public string? AddressDetail { get; set; }

        public bool IsDefault { get; set; }

        public bool IsBillingAddress { get; set; }

    }
}
