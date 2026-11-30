using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Entities.DTOs.PriceCalculation;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPriceCalculationService
    {
        Task<PriceCalculationDto?> GetByIdAsync(Guid id);

        Task<List<PriceCalculationDto>> GetAllAsync(Guid transportId);

        Task<PriceCalculationDto?> GetCurrentAsync(Guid transportId);

        Task<PriceCalculationDto> CalculateAsync(CalculatePriceDto request);
    }
}
