using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.DTOs.Permission;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IRoleService
    {
        Task<RoleDto?> GetByIdAsync(Guid id);

        Task<List<RoleDto>> GetAllAsync(
            bool? isActive = null,
            string? search = null);

        Task<RoleDto> AddAsync(
            CreateRoleDto request);

        Task<RoleDto?> UpdateAsync(
            Guid id,
            UpdateRoleDto request);

        Task<bool> DeleteAsync(Guid id);

        Task<List<PermissionDto>?> GetPermissionsAsync(
            Guid id);

        Task<List<PermissionDto>?> UpdatePermissionsAsync(
            Guid id,
            UpdateRolePermissionsDto request);
    }
}