using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Product
{
    public class UpdateProductDto
    {
        [Required(ErrorMessage = ApiValidationKeys.NameRequired)]
        [MaxLength(200, ErrorMessage = ApiValidationKeys.NameMaxLength200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = ApiValidationKeys.CodeRequired)]
        [MaxLength(50, ErrorMessage = ApiValidationKeys.CodeMaxLength50)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = ApiValidationKeys.DescriptionMaxLength1000)]
        public string? Description { get; set; }

        public bool CanBeSold { get; set; }

        public bool CanBeRented { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.SalePriceRange0999999999999_99)]
        public decimal? SalePrice { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.RentalPriceRange0999999999999_99)]
        public decimal? RentalPrice { get; set; }

        public RentalPriceType? RentalPriceType { get; set; }

    }
}
