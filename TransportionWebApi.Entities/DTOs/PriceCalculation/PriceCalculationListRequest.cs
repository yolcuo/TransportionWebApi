using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.PriceCalculation;

public class PriceCalculationListRequest : PaginationRequest
{
    public Guid TransportId { get; set; }

    public Guid? CompanyId { get; set; }

    public bool? IsCurrent { get; set; }

    public int? CalculationVersion { get; set; }
}