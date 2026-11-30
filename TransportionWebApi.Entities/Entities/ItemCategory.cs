namespace TransportionWebApi.Entities.Entities
{
    public class ItemCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        // Navigation Properties
        public ICollection<Item> Items { get; set; }
            = new List<Item>();
    }
}