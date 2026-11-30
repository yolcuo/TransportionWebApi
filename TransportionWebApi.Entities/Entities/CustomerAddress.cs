using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class CustomerAddress : BaseEntity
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

        public bool IsDefault { get; set; } = false;
        public bool IsBillingAddress { get; set; } = false;

        // Navigation Properties
        public Customer Customer { get; set; } = null!;
        public Country Country { get; set; } = null!;
        public City City { get; set; } = null!;
        public PostalCode PostalCode { get; set; } = null!;
    }
}