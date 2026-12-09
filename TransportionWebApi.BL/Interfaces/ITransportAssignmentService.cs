using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportAssignment;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportAssignmentService
    {
        Task<TransportAssignmentDto?> GetByIdAsync(Guid id);

        Task<List<TransportAssignmentDto>> GetAllAsync(Guid transportId);

        Task<TransportAssignmentDto?> GetCurrentAsync(Guid transportId);

        Task<TransportAssignmentDto> AddAsync(CreateTransportAssignmentDto request);

        Task<TransportAssignmentDto?> UpdateStatusAsync(Guid id, UpdateTransportAssignmentStatusDto request);
        Task<PagedResult<TransportAssignmentDto>> GetPagedAsync(
    TransportAssignmentListRequest request,
    CancellationToken cancellationToken = default);
    }
}
