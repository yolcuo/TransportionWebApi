namespace TransportionWebApi.Entities.Entities
{
    public class CompanyAddress : BaseEntity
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

        // Navigation Properties
        public Company Company { get; set; } = null!;
        public Country Country { get; set; } = null!;
        public City City { get; set; } = null!;
        public PostalCode PostalCode { get; set; } = null!;
    }
}