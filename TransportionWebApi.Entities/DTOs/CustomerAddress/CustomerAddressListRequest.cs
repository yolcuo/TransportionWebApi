using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.CustomerAddress
{
    public class CustomerAddressListRequest : PaginationRequest
    {
        public Guid? CustomerId { get; set; }

        public bool? IsDefault { get; set; }

        public bool? IsBillingAddress { get; set; }
    }
}