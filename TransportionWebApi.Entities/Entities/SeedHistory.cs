namespace TransportionWebApi.Entities.Entities
{
    public class SeedHistory : BaseEntity
    {
        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}