using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.ItemCategory
{
    public class UpdateItemCategoryDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

    }
}
