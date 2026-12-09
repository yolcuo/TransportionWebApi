using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Transport;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportService
    {
        Task<TransportDto?> GetByIdAsync(Guid id);

        Task<List<TransportDto>> GetAllAsync(Guid? customerId = null, TransportStatus? status = null, string? search = null);

        Task<TransportDto> AddAsync(CreateTransportDto request);

        Task<TransportDto?> UpdateAsync(Guid id, UpdateTransportDto request);

        Task<TransportDto?> UpdateStatusAsync(Guid id, UpdateTransportStatusDto request);

        Task<TransportDto?> UpdateActualDatesAsync(Guid id, UpdateTransportActualDatesDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<TransportDto?> UpdateDistancesAsync(
    Guid id,
    UpdateTransportDistanceDto request);
        Task<PagedResult<TransportDto>> GetPagedAsync(
    TransportListRequest request,
    CancellationToken cancellationToken = default);
    }
}
