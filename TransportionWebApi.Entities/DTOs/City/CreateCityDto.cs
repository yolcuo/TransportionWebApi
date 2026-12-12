using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.City
{
    public class CreateCityDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CityNameRequired)]
        [MaxLength(150, ErrorMessage = ApiValidationKeys.CityNameMaxLength150)]
        public string CityName { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CountryIdRequired)]
        public Guid CountryId { get; set; }
    }
}