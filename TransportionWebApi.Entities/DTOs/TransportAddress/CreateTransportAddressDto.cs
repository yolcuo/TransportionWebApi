using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAddress
{
    public class CreateTransportAddressDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.AddressRoleRequired)]
        public AddressRole AddressRole { get; set; }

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

        [MaxLength(500, ErrorMessage = ApiValidationKeys.AddressDetailMaxLength500)]
        public string? AddressDetail { get; set; }

        public int? FloorNumber { get; set; }

        public bool? HasElevator { get; set; }

        public bool? IsElevatorSuitable { get; set; }

        public bool? RequiresExternalLift { get; set; }

        public bool? HasParkingArea { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.WalkingDistanceRange0999999999999_99)]
        public decimal? WalkingDistance { get; set; }

        public bool? RequiresParkingPermit { get; set; }

        public bool? RequiresStreetClosure { get; set; }

        public PermitResponsible? StreetClosurePermitBy { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

    }
}
