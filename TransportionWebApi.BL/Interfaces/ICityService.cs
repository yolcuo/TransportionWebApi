using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.City;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICityService
    {
        Task<CityDto?> GetByIdAsync(Guid id);

        Task<List<CityDto>> GetAllAsync(
            Guid? countryId = null);

        Task<CityDto> AddAsync(
            CreateCityDto request);

        Task<CityDto?> UpdateAsync(
            Guid id,
            UpdateCityDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<CityDto>> GetPagedAsync(
    CityListRequest request,
    CancellationToken cancellationToken = default);
    }
}