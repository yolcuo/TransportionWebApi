using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.PostalCode
{
    public class UpdatePostalCodeDto
    {
        [Required(ErrorMessage = ApiValidationKeys.CodeRequired)]
        [MaxLength(20, ErrorMessage = ApiValidationKeys.CodeMaxLength20)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CityIdRequired)]
        public Guid CityId { get; set; }
    }
}