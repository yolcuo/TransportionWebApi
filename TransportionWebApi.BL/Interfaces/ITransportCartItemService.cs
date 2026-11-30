using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Entities.DTOs.TransportCartItem;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ITransportCartItemService
    {
        Task<TransportCartItemDto?> GetByIdAsync(Guid id);

        Task<List<TransportCartItemDto>> GetAllAsync(Guid transportId);

        Task<TransportCartItemDto> AddAsync(CreateTransportCartItemDto request);

        Task<TransportCartItemDto?> UpdateAsync(Guid id, UpdateTransportCartItemDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}
