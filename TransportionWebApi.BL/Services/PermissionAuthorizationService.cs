using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class PermissionAuthorizationService
        : IPermissionAuthorizationService
    {
        private readonly IGenericRepository<Personnel>
            _personnel;

        private readonly IGenericRepository<PersonnelRole>
            _personnelRole;

        private readonly IGenericRepository<Role>
            _role;

        private readonly IGenericRepository<RolePermission>
            _rolePermission;

        private readonly IGenericRepository<Permission>
            _permission;

        public PermissionAuthorizationService(
            IGenericRepository<Personnel> personnel,
            IGenericRepository<PersonnelRole> personnelRole,
            IGenericRepository<Role> role,
            IGenericRepository<RolePermission> rolePermission,
            IGenericRepository<Permission> permission)
        {
            _personnel = personnel;
            _personnelRole = personnelRole;
            _role = role;
            _rolePermission = rolePermission;
            _permission = permission;
        }

        public async Task<bool> HasPermissionAsync(
            Guid personnelId,
            string permissionCode)
        {
            if (personnelId == Guid.Empty ||
                string.IsNullOrWhiteSpace(permissionCode))
            {
                return false;
            }

            var permissions =
                await GetPermissionsAsync(personnelId);

            return permissions.Contains(
                permissionCode.Trim());
        }

        public async Task<HashSet<string>> GetPermissionsAsync(
            Guid personnelId)
        {
            var result = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            if (personnelId == Guid.Empty)
                return result;

            // 1. Personnel kontrolü

            var personnel =
                await _personnel.GetByIdAsync(personnelId);

            if (personnel == null ||
                !personnel.IsActive ||
                personnel.IsDeleted ||
                string.IsNullOrWhiteSpace(personnel.Username) ||
                string.IsNullOrWhiteSpace(personnel.PasswordHash))
            {
                return result;
            }

            // 2. Personelin rol ilişkileri

            var personnelRoles =
                await _personnelRole.GetAllAsync(x =>
                    x.PersonnelId == personnelId);

            var roleIds = personnelRoles
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            if (roleIds.Count == 0)
                return result;

            // 3. Aktif roller

            var roles = await _role.GetAllAsync(x =>
                roleIds.Contains(x.Id) &&
                x.IsActive);

            var activeRoleIds = roles
                .Select(x => x.Id)
                .ToList();

            if (activeRoleIds.Count == 0)
                return result;

            // 4. Rollerin permission ilişkileri

            var rolePermissions =
                await _rolePermission.GetAllAsync(x =>
                    activeRoleIds.Contains(x.RoleId));

            var permissionIds = rolePermissions
                .Select(x => x.PermissionId)
                .Distinct()
                .ToList();

            if (permissionIds.Count == 0)
                return result;

            // 5. Aktif permission kayıtları

            var permissions =
                await _permission.GetAllAsync(x =>
                    permissionIds.Contains(x.Id) &&
                    x.IsActive);

            return permissions
                .Select(x => x.Code)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(
                    StringComparer.OrdinalIgnoreCase);
        }
    }
}