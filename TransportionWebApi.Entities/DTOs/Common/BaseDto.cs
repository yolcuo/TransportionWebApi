namespace TransportionWebApi.Entities.DTOs.Common
{
    public abstract class BaseDto
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }
    }
}