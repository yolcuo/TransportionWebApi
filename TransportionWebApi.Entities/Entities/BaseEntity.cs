using TransportionWebApi.Core.Interfaces;

namespace TransportionWebApi.Entities.Entities
{
    public abstract class BaseEntity : IEntity<Guid>
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

    }
}
