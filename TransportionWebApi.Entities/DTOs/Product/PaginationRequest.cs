using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Product
{
    public class ProductListRequest : PaginationRequest
    {
        public bool? CanBeSold { get; set; }

        public bool? CanBeRented { get; set; }

        public RentalPriceType? RentalPriceType { get; set; }
    }
}