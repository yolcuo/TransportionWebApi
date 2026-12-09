using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.PostalCode
{
    public class PostalCodeListRequest : PaginationRequest
    {
        public Guid? CityId { get; set; }
    }
}