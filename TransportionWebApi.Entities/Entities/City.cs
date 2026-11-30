namespace TransportionWebApi.Entities.Entities
{
    public class City : BaseEntity
    {
        public string CityName { get; set; } = string.Empty;
        public Guid CountryId { get; set; }

        // Navigation Properties
        public Country Country { get; set; } = null!;
        public ICollection<PostalCode> PostalCodes { get; set; } = new List<PostalCode>();
    }
}