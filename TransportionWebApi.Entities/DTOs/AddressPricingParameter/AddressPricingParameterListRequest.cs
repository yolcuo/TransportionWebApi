using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.AddressPricingParameter
{
    public class AddressPricingParameterListRequest : PaginationRequest
    {
        public bool? IsActive { get; set; }
    }
}