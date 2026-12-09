using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportAddress;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportAddressService
    {
        Task<TransportAddressDto?> GetByIdAsync(Guid id);

        Task<List<TransportAddressDto>> GetAllAsync(Guid transportId);

        Task<TransportAddressDto> AddAsync(CreateTransportAddressDto request);

        Task<TransportAddressDto?> UpdateAsync(Guid id, UpdateTransportAddressDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<TransportAddressDto>> GetPagedAsync(
    TransportAddressListRequest request,
    CancellationToken cancellationToken = default);
    }
}
