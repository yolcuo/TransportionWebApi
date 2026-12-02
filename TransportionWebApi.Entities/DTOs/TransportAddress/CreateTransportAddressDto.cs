using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAddress
{
    public class CreateTransportAddressDto
    {
        [Required]
        public Guid TransportId { get; set; }

        [Required]
        public AddressRole AddressRole { get; set; }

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

        [MaxLength(500)]
        public string? AddressDetail { get; set; }

        public int? FloorNumber { get; set; }

        public bool? HasElevator { get; set; }

        public bool? IsElevatorSuitable { get; set; }

        public bool? RequiresExternalLift { get; set; }

        public bool? HasParkingArea { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal? WalkingDistance { get; set; }

        public bool? RequiresParkingPermit { get; set; }

        public bool? RequiresStreetClosure { get; set; }

        public PermitResponsible? StreetClosurePermitBy { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

    }
}
