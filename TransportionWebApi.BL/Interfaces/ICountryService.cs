using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Country;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICountryService
    {
        Task<CountryDto?> GetByIdAsync(Guid id);

        Task<List<CountryDto>> GetAllAsync();

        Task<CountryDto> AddAsync(
            CreateCountryDto request);

        Task<CountryDto?> UpdateAsync(
            Guid id,
            UpdateCountryDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PagedResult<CountryDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default);
    }
}