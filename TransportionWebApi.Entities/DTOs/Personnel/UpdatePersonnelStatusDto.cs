using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelStatusDto
    {
        [Required(ErrorMessage = ApiValidationKeys.IsActiveRequired)]
        public bool? IsActive { get; set; }
    }
}