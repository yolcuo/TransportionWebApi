using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.DTOs.TransportAddress;

public class TransportAddressListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public AddressRole? AddressRole { get; set; }

    public AddressType? AddressType { get; set; }
}