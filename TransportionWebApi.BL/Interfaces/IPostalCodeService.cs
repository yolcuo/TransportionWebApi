using TransportionWebApi.Entities.DTOs.PostalCode;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPostalCodeService
    {
        Task<PostalCodeDto?> GetByIdAsync(Guid id);

        Task<List<PostalCodeDto>> GetAllAsync(
            Guid? cityId = null);

        Task<PostalCodeDto> AddAsync(
            CreatePostalCodeDto request);

        Task<PostalCodeDto?> UpdateAsync(
            Guid id,
            UpdatePostalCodeDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}