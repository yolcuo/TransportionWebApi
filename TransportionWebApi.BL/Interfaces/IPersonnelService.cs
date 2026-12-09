using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Personnel;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPersonnelService
    {
        Task<PersonnelDto?> GetByIdAsync(Guid id);

        Task<List<PersonnelDto>> GetAllAsync(
            Guid? roleId = null,
            bool? isActive = null,
            string? search = null);

        Task<PersonnelDto> AddAsync(
            CreatePersonnelDto request);

        Task<PersonnelDto?> UpdateAsync(
            Guid id,
            UpdatePersonnelDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<PersonnelDto?> UpdateRolesAsync(
            Guid id,
            UpdatePersonnelRolesDto request);

        Task<PersonnelDto?> UpdateStatusAsync(
            Guid id,
            UpdatePersonnelStatusDto request);
        Task<PersonnelDto?> UpdateAccountAsync(
    Guid id,
    UpdatePersonnelAccountDto request);

        Task<PersonnelDto?> ResetPasswordAsync(
            Guid id,
            ResetPersonnelPasswordDto request);

        Task<PagedResult<PersonnelDto>> GetPagedAsync(
    PersonnelListRequest request,
    CancellationToken cancellationToken = default);
    }

}