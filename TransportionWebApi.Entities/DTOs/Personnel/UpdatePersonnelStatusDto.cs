using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Personnel
{
    public class UpdatePersonnelStatusDto
    {
        [Required]
        public bool? IsActive { get; set; }
    }
}