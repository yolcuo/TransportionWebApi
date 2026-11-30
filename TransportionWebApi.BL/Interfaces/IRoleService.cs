using TransportionWebApi.Entities.DTOs.Role;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IRoleService
    {
        Task<RoleDto?> GetByIdAsync(Guid id);

        Task<List<RoleDto>> GetAllAsync();

        Task<RoleDto> AddAsync(CreateRoleDto request);

        Task<RoleDto?> UpdateAsync(
            Guid id,
            UpdateRoleDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}