using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.CompanyAddress
{
    public class CompanyAddressListRequest : PaginationRequest
    {
        public Guid? CompanyId { get; set; }
    }
}