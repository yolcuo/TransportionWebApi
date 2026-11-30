using System;
using TransportionWebApi.Entities.DTOs.Common;

namespace TransportionWebApi.Entities.DTOs.CompanyAddress
{
    public class CompanyAddressDto : BaseDto
    {
        public Guid CompanyId { get; set; }

        public string AddressTitle { get; set; } = string.Empty;

        public Guid CountryId { get; set; }

        public Guid CityId { get; set; }

        public Guid PostalCodeId { get; set; }

        public string Street { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public string? AddressDetail { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

    }
}
