using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.Item
{
    public class UpdateItemDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(200, ErrorMessage = ApiValidationKeys.NameMaxLength200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CodeRequired)]
        [MaxLength(50, ErrorMessage = ApiValidationKeys.CodeMaxLength50)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.ItemCategoryIdRequired)]
        public Guid CategoryId { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultWidthRange0999999999999_99)]
        public decimal DefaultWidth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultHeightRange0999999999999_99)]
        public decimal DefaultHeight { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultDepthRange0999999999999_99)]
        public decimal DefaultDepth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultVolumeRange0999999999999_99)]
        public decimal DefaultVolume { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultWeightRange0999999999999_99)]
        public decimal DefaultWeight { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultPriceRange0999999999999_99)]
        public decimal DefaultPrice { get; set; }

        public bool CanBeAssembled { get; set; }

        public bool CanBeDisassembled { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultAssemblyPriceRange0999999999999_99)]
        public decimal DefaultAssemblyPrice { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DefaultDisassemblyPriceRange0999999999999_99)]
        public decimal DefaultDisassemblyPrice { get; set; }

    }
}
