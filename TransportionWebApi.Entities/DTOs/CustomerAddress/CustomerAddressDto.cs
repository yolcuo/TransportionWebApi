using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.CustomerAddress
{
    public class CustomerAddressDto : BaseDto
    {
        public Guid CustomerId { get; set; }

        public string AddressTitle { get; set; } = string.Empty;

        public AddressType AddressType { get; set; }

        public Guid CountryId { get; set; }

        public Guid CityId { get; set; }

        public Guid PostalCodeId { get; set; }

        public string Street { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public int? FloorNumber { get; set; }

        public string? AddressDetail { get; set; }

        public bool IsDefault { get; set; }

        public bool IsBillingAddress { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string CustomerDisplayName { get; set; } = string.Empty;

    }
}
