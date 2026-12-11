using TransportionWebApi.Entities.DTOs.Dashboard;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync(
            DashboardSummaryRequest request,
            CancellationToken cancellationToken = default);

        Task<List<DashboardTransportTrendDto>>
            GetTransportTrendAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default);

        Task<List<DashboardOfferTrendDto>>
            GetOfferTrendAsync(
                DashboardSummaryRequest request,
                CancellationToken cancellationToken = default);
        Task<List<DashboardCompanyStatisticsDto>>
    GetCompanyStatisticsAsync(
        DashboardSummaryRequest request,
        CancellationToken cancellationToken = default);
        Task<List<DashboardPersonnelStatisticsDto>>
    GetPersonnelStatisticsAsync(
        DashboardSummaryRequest request,
        CancellationToken cancellationToken = default);
        Task<List<DashboardUpcomingTransportDto>>
    GetUpcomingTransportsAsync(
        DashboardUpcomingTransportsRequest request,
        CancellationToken cancellationToken = default);
    }
}