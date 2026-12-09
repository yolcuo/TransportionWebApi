namespace TransportionWebApi.BL.Models
{
    public class OfferAddressSnapshot
    {
        public string AddressRole { get; set; } = string.Empty;

        public string AddressType { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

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

        public string? StreetClosurePermitBy { get; set; }
    }
}