using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.PostalCode
{
    public class CreatePostalCodeDto
    {
        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public Guid CityId { get; set; }
    }
}