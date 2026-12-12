using TransportionWebApi.Core.Constants;
using System;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Entities.DTOs.TransportItem
{
    public class CreateTransportItemDto
    {
        [Required(ErrorMessage = ApiValidationKeys.TransportIdRequired)]
        public Guid TransportId { get; set; }

        [Required(ErrorMessage = ApiValidationKeys.ItemIdRequired)]
        public Guid ItemId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = ApiValidationKeys.QuantityRange12147483647)]
        public int Quantity { get; set; } = 1;

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.WidthRange0999999999999_99)]
        public decimal? Width { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.HeightRange0999999999999_99)]
        public decimal? Height { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.DepthRange0999999999999_99)]
        public decimal? Depth { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.VolumeRange0999999999999_99)]
        public decimal? Volume { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = ApiValidationKeys.WeightRange0999999999999_99)]
        public decimal? Weight { get; set; }

        public bool RequiresAssembly { get; set; }

        public bool RequiresDisassembly { get; set; }

    }
}
