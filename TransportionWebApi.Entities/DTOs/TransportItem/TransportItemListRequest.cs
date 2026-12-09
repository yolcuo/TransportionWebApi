using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.TransportItem;

public class TransportItemListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public Guid? ItemId { get; set; }

    public bool? RequiresAssembly { get; set; }

    public bool? RequiresDisassembly { get; set; }
}