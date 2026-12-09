using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportOfferHistory;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportOfferHistoryService
    {
        Task<TransportOfferHistoryDto?> GetByIdAsync(Guid id);

        Task<List<TransportOfferHistoryDto>> GetAllAsync(Guid transportId);

        Task<TransportOfferHistoryDto> AddAsync(CreateTransportOfferHistoryDto request);

        Task<TransportOfferHistoryDto?> UpdateStatusAsync(Guid id, UpdateOfferStatusDto request);
        Task<PagedResult<TransportOfferHistoryDto>> GetPagedAsync(
    TransportOfferHistoryListRequest request,
    CancellationToken cancellationToken = default);
    }
}
