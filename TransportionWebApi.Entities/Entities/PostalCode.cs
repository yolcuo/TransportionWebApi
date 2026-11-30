namespace TransportionWebApi.Entities.Entities
{
    public class PostalCode : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public Guid CityId { get; set; }

        // Navigation Property
        public City City { get; set; } = null!;
    }
}