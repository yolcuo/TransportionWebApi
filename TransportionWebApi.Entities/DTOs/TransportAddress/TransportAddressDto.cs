using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAddress
{
    public class TransportAddressDto : BaseDto
    {
        public Guid TransportId { get; set; }

        public AddressRole AddressRole { get; set; }

        public AddressType AddressType { get; set; }

        public Guid CountryId { get; set; }

        public Guid CityId { get; set; }

        public Guid PostalCodeId { get; set; }

        public string Street { get; set; } = string.Empty;

        public string HouseNumber { get; set; } = string.Empty;

        public string? AddressDetail { get; set; }

        public int? FloorNumber { get; set; }

        public bool? HasElevator { get; set; }

        public bool? IsElevatorSuitable { get; set; }

        public bool? RequiresExternalLift { get; set; }

        public bool? HasParkingArea { get; set; }

        public decimal? WalkingDistance { get; set; }

        public bool? RequiresParkingPermit { get; set; }

        public bool? RequiresStreetClosure { get; set; }

        public PermitResponsible? StreetClosurePermitBy { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string CountryName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

    }
}
