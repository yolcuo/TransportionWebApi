using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportOfferHistory;

public class TransportOfferHistoryListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public Guid? PriceCalculationId { get; set; }

    public OfferStatus? OfferStatus { get; set; }

    public OfferChangeReason? ChangeReason { get; set; }
}