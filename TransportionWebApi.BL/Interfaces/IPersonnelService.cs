using TransportionWebApi.Entities.DTOs.Personnel;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPersonnelService
    {
        Task<PersonnelDto?> GetByIdAsync(Guid id);

        Task<List<PersonnelDto>> GetAllAsync();

        Task<PersonnelDto> AddAsync(
            CreatePersonnelDto request);

        Task<PersonnelDto?> UpdateAsync(
            Guid id,
            UpdatePersonnelDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}