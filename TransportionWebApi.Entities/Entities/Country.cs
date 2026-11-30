namespace TransportionWebApi.Entities.Entities
{
    public class Country : BaseEntity
    {
        public string CountryName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;

        // Navigation Properties
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}