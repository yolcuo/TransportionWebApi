using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.City
{
    public class CityListRequest : PaginationRequest
    {
        public Guid? CountryId { get; set; }
    }
}