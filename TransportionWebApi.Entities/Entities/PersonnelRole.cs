namespace TransportionWebApi.Entities.Entities
{
    public class PersonnelRole : BaseEntity
    {
        public Guid PersonnelId { get; set; }

        public Guid RoleId { get; set; }

        // Navigation Properties
        public Personnel Personnel { get; set; } = null!;

        public Role Role { get; set; } = null!;
    }
}