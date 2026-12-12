using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Country
{
    public class CreateCountryDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CountryNameRequired)]
        [MaxLength(100, ErrorMessage = ApiValidationKeys.CountryNameMaxLength100)]
        public string CountryName { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CountryCodeRequired)]
        [StringLength(2, MinimumLength = 2, ErrorMessage = ApiValidationKeys.CountryCodeTwoLetters)]
        [RegularExpression("^[a-zA-Z]{2}$", ErrorMessage = ApiValidationKeys.CountryCodeTwoLetters)]
        public string CountryCode { get; set; } = string.Empty;
    }
}