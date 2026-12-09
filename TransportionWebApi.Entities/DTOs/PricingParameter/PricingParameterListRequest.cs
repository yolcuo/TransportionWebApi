using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.PricingParameter
{
    public class PricingParameterListRequest : PaginationRequest
    {
        public TransportType? TransportType { get; set; }

        public TransportScope? TransportScope { get; set; }

        public bool? IsActive { get; set; }
    }
}