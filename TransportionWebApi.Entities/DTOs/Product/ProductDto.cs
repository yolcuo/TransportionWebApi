using System;
using TransportionWebApi.Entities.DTOs.Common;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Product
{
    public class ProductDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool CanBeSold { get; set; }

        public bool CanBeRented { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? RentalPrice { get; set; }

        public RentalPriceType? RentalPriceType { get; set; }

    }
}
