using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.ItemCategory
{
    public class UpdateItemCategoryDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(150, ErrorMessage = ApiValidationKeys.NameMaxLength150)]
        public string Name { get; set; } = string.Empty;

    }
}
