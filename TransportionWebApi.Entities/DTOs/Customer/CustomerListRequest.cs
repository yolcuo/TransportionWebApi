using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.Customer
{
    public class CustomerListRequest : PaginationRequest
    {
        public CustomerType? CustomerType { get; set; }
    }
}