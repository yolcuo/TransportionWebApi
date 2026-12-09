using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.Item
{
    public class ItemListRequest : PaginationRequest
    {
        public Guid? CategoryId { get; set; }
    }
}