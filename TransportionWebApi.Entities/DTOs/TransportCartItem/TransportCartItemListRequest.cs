using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportCartItem;

public class TransportCartItemListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public CartItemType? ItemType { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? ServiceId { get; set; }

    public TransactionType? TransactionType { get; set; }
}