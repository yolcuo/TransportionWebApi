using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Country
{
    public class CreateCountryDto
    {
        [Required]
        [MaxLength(100)]
        public string CountryName { get; set; } = string.Empty;

        [Required]
        [StringLength(2, MinimumLength = 2)]
        [RegularExpression("^[a-zA-Z]{2}$")]
        public string CountryCode { get; set; } = string.Empty;
    }
}