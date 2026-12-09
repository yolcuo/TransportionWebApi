using System.Data;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Permission;
using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _role;
        private readonly IGenericRepository<PersonnelRole> _personnelRole;
        private readonly IGenericRepository<Permission> _permission;
        private readonly IGenericRepository<RolePermission> _rolePermission;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        private static readonly HashSet<string> ReservedRoleCodes =
    new(StringComparer.OrdinalIgnoreCase)
    {
        RoleCodes.Admin,
        RoleCodes.Manager,
        RoleCodes.Personnel
    };

        public RoleService(
            IGenericRepository<Role> role,
            IGenericRepository<PersonnelRole> personnelRole,
            IGenericRepository<Permission> permission,
            IGenericRepository<RolePermission> rolePermission,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _role = role;
            _personnelRole = personnelRole;
            _permission = permission;
            _rolePermission = rolePermission;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        #region Get

        public async Task<RoleDto?> GetByIdAsync(Guid id)
        {
            var entity = await _role.GetByIdAsync(id);

            if (entity == null)
                return null;

            return Map(entity);
        }

        public async Task<List<RoleDto>> GetAllAsync(
            bool? isActive = null,
            string? search = null)
        {
            search = Normalize(search);

            var roles = await _role.GetAllAsync(x =>
                (!isActive.HasValue ||
                    x.IsActive == isActive.Value)
                &&
                (search == null ||
                    x.Name.Contains(search) ||
                    x.Code.Contains(search) ||
                    (x.Description != null &&
                        x.Description.Contains(search))));

            return roles
                .Select(Map)
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id)
                .ToList();
        }

        #endregion

        #region Add

        public async Task<RoleDto> AddAsync(
    CreateRoleDto request)
        {
            await EnsureRoleManagementPermissionAsync(
    PermissionCodes.RoleCreate);
            var name = Normalize(request.Name);

            var code = Normalize(request.Code)?
                .ToUpperInvariant();

            ValidateRole(
                name,
                code,
                request.Description);

            if (ReservedRoleCodes.Contains(code!))
            {
                throw new ConflictException(
                    "This role code is reserved for system roles.");
            }

            if (await _role.AnyAsync(x => x.Name == name))
            {
                throw new ConflictException(
                    "Role name already exists.");
            }

            if (await _role.AnyAsync(x => x.Code == code))
            {
                throw new ConflictException(
                    "Role code already exists.");
            }

            var entity = new Role
            {
                Id = Guid.NewGuid(),

                Name = name!,
                Code = code!,
                Description = Normalize(request.Description),

                IsActive = request.IsActive,
                IsSystemRole = false,

                CreatedDate = DateTime.UtcNow
            };

            await _role.AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();

            return Map(entity);
        }

        #endregion

        #region Update

        public async Task<RoleDto?> UpdateAsync(
    Guid id,
    UpdateRoleDto request)
        {
            await EnsureRoleManagementPermissionAsync(
    PermissionCodes.RoleUpdate);
            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var entity = await _role.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();

                    return null;
                }

                if (!request.IsActive.HasValue)
                {
                    throw new ValidationException(
                        "IsActive is required.");
                }

                var name = Normalize(request.Name);

                ValidateRole(
                    name,
                    entity.Code,
                    request.Description);

                if (entity.IsSystemRole &&
                    !request.IsActive.Value)
                {
                    throw new ConflictException(
                        "System roles cannot be deactivated.");
                }

                var nameExists = await _role.AnyAsync(x =>
                    x.Id != id &&
                    x.Name == name);

                if (nameExists)
                {
                    throw new ConflictException(
                        "Role name already exists.");
                }

                entity.Name = name!;

                entity.Description =
                    Normalize(request.Description);

                entity.IsActive = request.IsActive.Value;

                _role.Update(entity);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return Map(entity);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }

        #endregion

        #region Delete

        public async Task<bool> DeleteAsync(Guid id)
        {
            await EnsureRoleManagementPermissionAsync(
    PermissionCodes.RoleDelete);
            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var entity = await _role.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return false;
                }

                if (entity.IsSystemRole)
                {
                    throw new ConflictException(
                        "System roles cannot be deleted.");
                }

                var isAssigned =
                    await _personnelRole.AnyAsync(x =>
                        x.RoleId == id);

                if (isAssigned)
                {
                    throw new ConflictException(
                        "The role cannot be deleted because " +
                        "it is assigned to one or more personnel.");
                }

                var rolePermissions =
                    await _rolePermission.GetAllAsync(x =>
                        x.RoleId == id);

                if (rolePermissions.Count > 0)
                {
                    _rolePermission.DeleteRange(
                        rolePermissions);
                }

                entity.IsActive = false;

                _role.Delete(entity);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        #endregion

        #region Permissions

        public async Task<List<PermissionDto>?>
            GetPermissionsAsync(Guid id)
        {
            var entity = await _role.GetByIdAsync(id);

            if (entity == null)
                return null;

            return await GetRolePermissionsAsync(id);
        }

        public async Task<List<PermissionDto>?>
            UpdatePermissionsAsync(
                Guid id,
                UpdateRolePermissionsDto request)
        {
            await EnsureRoleManagementPermissionAsync(
    PermissionCodes.RoleManagePermissions);
            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var entity = await _role.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return null;
                }

                if (entity.Code == RoleCodes.Admin)
                {
                    throw new ConflictException(
                        "Administrator role permissions " +
                        "cannot be modified.");
                }

                var newPermissionIds =
                    await ValidatePermissionsAsync(
                        request.PermissionIds);

                var currentPermissions =
                    await _rolePermission.GetAllAsync(x =>
                        x.RoleId == id);

                var currentPermissionIds =
                    currentPermissions
                        .Select(x => x.PermissionId)
                        .ToHashSet();

                var permissionsToRemove =
                    currentPermissions
                        .Where(x =>
                            !newPermissionIds.Contains(
                                x.PermissionId))
                        .ToList();

                var permissionsToAdd =
                    newPermissionIds
                        .Where(x =>
                            !currentPermissionIds.Contains(x))
                        .Select(permissionId =>
                            new RolePermission
                            {
                                Id = Guid.NewGuid(),
                                RoleId = id,
                                PermissionId = permissionId,
                                CreatedDate = DateTime.UtcNow
                            })
                        .ToList();

                if (permissionsToRemove.Count > 0)
                {
                    _rolePermission.DeleteRange(
                        permissionsToRemove);
                }

                if (permissionsToAdd.Count > 0)
                {
                    await _rolePermission.AddRangeAsync(
                        permissionsToAdd);
                }

                if (permissionsToRemove.Count > 0 ||
                    permissionsToAdd.Count > 0)
                {
                    _role.Update(entity);
                }

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return await GetRolePermissionsAsync(id);
        }

        private async Task<List<PermissionDto>>
            GetRolePermissionsAsync(Guid roleId)
        {
            var rolePermissions =
                await _rolePermission.GetAllAsync(x =>
                    x.RoleId == roleId);

            var permissionIds = rolePermissions
                .Select(x => x.PermissionId)
                .Distinct()
                .ToList();

            if (permissionIds.Count == 0)
            {
                return new List<PermissionDto>();
            }

            var permissions =
                await _permission.GetAllAsync(x =>
                    permissionIds.Contains(x.Id));

            return permissions
                .Select(MapPermission)
                .OrderBy(x => x.Module)
                .ThenBy(x => x.Name)
                .ToList();
        }

        #endregion

        #region Validation

        private static void ValidateRole(
            string? name,
            string? code,
            string? description)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Role name is required.");
            }
            else if (name.Length > 100)
            {
                errors.Add(
                    "Role name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add("Role code is required.");
            }
            else
            {
                if (code.Length > 50)
                {
                    errors.Add(
                        "Role code cannot exceed 50 characters.");
                }

                if (!Regex.IsMatch(code, "^[A-Z0-9_]+$"))
                {
                    errors.Add(
                        "Role code contains invalid characters.");
                }
            }

            if (description != null &&
                description.Length > 500)
            {
                errors.Add(
                    "Description cannot exceed 500 characters.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        private async Task<List<Guid>>
            ValidatePermissionsAsync(
                List<Guid>? permissionIds)
        {
            if (permissionIds == null)
            {
                throw new ValidationException(
                    "PermissionIds is required.");
            }

            if (permissionIds.Any(x => x == Guid.Empty))
            {
                throw new ValidationException(
                    "Invalid permission ID.");
            }

            var distinctIds = permissionIds
                .Distinct()
                .ToList();

            if (distinctIds.Count != permissionIds.Count)
            {
                throw new ValidationException(
                    "Duplicate permissions are not allowed.");
            }

            if (distinctIds.Count == 0)
                return distinctIds;

            var permissions =
                await _permission.GetAllAsync(x =>
                    distinctIds.Contains(x.Id) &&
                    x.IsActive);

            if (permissions.Count != distinctIds.Count)
            {
                throw new ValidationException(
                    "One or more permissions do not " +
                    "exist or are inactive.");
            }

            return distinctIds;
        }

        #endregion

        #region Mapping

        private static RoleDto Map(Role entity)
        {
            return new RoleDto
            {
                Id = entity.Id,

                Name = entity.Name,
                Code = entity.Code,
                Description = entity.Description,

                IsActive = entity.IsActive,
                IsSystemRole = entity.IsSystemRole,

                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy
            };
        }

        private static PermissionDto MapPermission(
            Permission entity)
        {
            return new PermissionDto
            {
                Id = entity.Id,

                Name = entity.Name,
                Code = entity.Code,
                Module = entity.Module,
                Description = entity.Description,

                IsActive = entity.IsActive,

                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy
            };
        }

        #endregion

        #region Helpers

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        #endregion
        private async Task EnsureRoleManagementPermissionAsync(
    string permissionCode)
        {
            if (!await _currentUserService.IsInRoleAsync(RoleCodes.Admin) ||
                !await _currentUserService.HasPermissionAsync(permissionCode))
            {
                throw new ForbiddenException(
                    "You do not have permission to manage roles.");
            }
        }

        public async Task<PagedResult<RoleDto>> GetPagedAsync(
    RoleListRequest request,
    CancellationToken cancellationToken = default)
        {
            var search = Normalize(request.Search);
            var sortBy = request.SortBy?.Trim().ToLowerInvariant();

            IOrderedQueryable<Role> Sort<TKey>(
                IQueryable<Role> query,
                Expression<Func<Role, TKey>> key)
                => request.SortDescending
                    ? query.OrderByDescending(key)
                    : query.OrderBy(key);

            var result = await _role.GetPagedAsync(
                request,
                query => sortBy switch
                {
                    "name" => Sort(query, x => x.Name),

                    "code" => Sort(query, x => x.Code),

                    "isactive" => Sort(query, x => x.IsActive),

                    "issystemrole" => Sort(query, x => x.IsSystemRole),

                    "updateddate" => Sort(query, x => x.UpdatedDate),

                    null or "" or "createddate" =>
                        Sort(query, x => x.CreatedDate),

                    _ => throw new ValidationException("Invalid SortBy.")
                },
                x =>
                    (!request.IsActive.HasValue ||
                        x.IsActive == request.IsActive.Value)
                    &&
                    (!request.IsSystemRole.HasValue ||
                        x.IsSystemRole == request.IsSystemRole.Value)
                    &&
                    (search == null ||
                        x.Name.Contains(search) ||
                        x.Code.Contains(search) ||
                        (x.Description != null &&
                            x.Description.Contains(search))),
                cancellationToken);

            return result.WithItems(
                result.Items.Select(Map).ToList());
        }

    }
}