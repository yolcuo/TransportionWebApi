using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.City
{
    public class UpdateCityDto
    {
        [Required]
        [MaxLength(150)]
        public string CityName { get; set; } = string.Empty;

        [Required]
        public Guid CountryId { get; set; }
    }
}