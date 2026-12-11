using System.Data;
using System.Linq.Expressions;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Personnel;
using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.Entities;
namespace TransportionWebApi.BL.Services
{
    public class PersonnelService : IPersonnelService
    {
        private readonly IGenericRepository<Personnel> _personnel;
        private readonly IGenericRepository<Role> _role;
        private readonly IGenericRepository<PersonnelRole> _personnelRole;
        private readonly IGenericRepository<RefreshToken> _refreshToken;
        private readonly IGenericRepository<Transport> _transport;

        private readonly IPasswordService _passwordService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;


        public PersonnelService(
            IGenericRepository<Personnel> personnel,
            IGenericRepository<Role> role,
            IGenericRepository<PersonnelRole> personnelRole,
            IGenericRepository<RefreshToken> refreshToken,
            IGenericRepository<Transport> transport,
            IPasswordService passwordService,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _personnel = personnel;
            _role = role;
            _personnelRole = personnelRole;
            _refreshToken = refreshToken;
            _transport = transport;

            _passwordService = passwordService;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        #region Get

        public async Task<PersonnelDto?> GetByIdAsync(Guid id)
        {
            var entity = await _personnel.GetByIdAsync(id);

            if (entity == null)
                return null;

            return await MapAsync(entity);
        }

        public async Task<List<PersonnelDto>> GetAllAsync(
            Guid? roleId = null,
            bool? isActive = null,
            string? search = null)
        {
            search = Normalize(search);

            var personnels = await _personnel.GetAllAsync(x =>
                (!isActive.HasValue ||
                    x.IsActive == isActive.Value)
                &&
                (search == null ||
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    (x.Username != null &&
                        x.Username.Contains(search)) ||
                    (x.Mail != null &&
                        x.Mail.Contains(search)) ||
                    (x.Telephone != null &&
                        x.Telephone.Contains(search)) ||
                    (x.GovernmentId != null &&
                        x.GovernmentId.Contains(search))));

            if (roleId.HasValue)
            {
                var roleAssignments =
                    await _personnelRole.GetAllAsync(
                        x => x.RoleId == roleId.Value);

                var personnelIds = roleAssignments
                    .Select(x => x.PersonnelId)
                    .ToHashSet();

                personnels = personnels
                    .Where(x => personnelIds.Contains(x.Id))
                    .ToList();
            }

            return await MapListAsync(personnels);
        }

        #endregion

        #region Add

        public async Task<PersonnelDto> AddAsync(
            CreatePersonnelDto request)
        {
            await EnsurePersonnelPermissionAsync(
    PermissionCodes.PersonnelCreate);

            await EnsureCanAssignRolesAsync(request.RoleIds);
            ValidatePersonnel(
                request.FirstName,
                request.LastName,
                request.Gender,
                request.BirthDay);

            
            var username = Normalize(request.Username);

            var hasUsername = username != null;
            var hasPassword = request.Password != null;

            if (hasUsername != hasPassword)
            {
                throw new ValidationException(
                    "Username and password must be provided together.");
            }

            string? passwordHash = null;

            if (hasUsername)
            {
                await ValidateUsernameAsync(username!);

                passwordHash = _passwordService.HashPassword(
                    request.Password!);
            }

            var entity = new Personnel
            {
                Id = Guid.NewGuid(),

                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),

                GovernmentId = Normalize(request.GovernmentId),
                PassportNo = Normalize(request.PassportNo),
                Gender = request.Gender,
                BirthDay = request.BirthDay?.Date,

                DialCode = Normalize(request.DialCode),
                Telephone = Normalize(request.Telephone),
                Mail = Normalize(request.Mail),
                Title = Normalize(request.Title),

                Username = username,
                PasswordHash = passwordHash,

                IsActive = request.IsActive,
                FailedLoginCount = 0,
                MustChangePassword = hasUsername,

                PasswordChangedDate = hasUsername
                    ? DateTime.UtcNow
                    : null,

                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var roleIds = await ValidateRolesAsync(
                    request.RoleIds);

                await _personnel.AddAsync(entity);

                var personnelRoles = roleIds.Select(roleId =>
                    new PersonnelRole
                    {
                        Id = Guid.NewGuid(),
                        PersonnelId = entity.Id,
                        RoleId = roleId,
                        CreatedDate = DateTime.UtcNow
                    }).ToList();

                await _personnelRole.AddRangeAsync(
                    personnelRoles);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            return await MapAsync(entity);
        }

        #endregion

        #region Update

        public async Task<PersonnelDto?> UpdateAsync(
            Guid id,
            UpdatePersonnelDto request)
        {
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelUpdate);
            var entity = await _personnel.GetByIdAsync(id);

            if (entity == null)
                return null;

            ValidatePersonnel(
                request.FirstName,
                request.LastName,
                request.Gender,
                request.BirthDay);

            entity.FirstName = request.FirstName.Trim();
            entity.LastName = request.LastName.Trim();

            entity.GovernmentId =
                Normalize(request.GovernmentId);

            entity.PassportNo =
                Normalize(request.PassportNo);

            entity.Gender = request.Gender;
            entity.BirthDay = request.BirthDay?.Date;

            entity.DialCode = Normalize(request.DialCode);
            entity.Telephone = Normalize(request.Telephone);
            entity.Mail = Normalize(request.Mail);
            entity.Title = Normalize(request.Title);

            _personnel.Update(entity);

            await _unitOfWork.SaveChangesAsync();

            return await MapAsync(entity);
        }

        #endregion

        #region Update Roles

        public async Task<PersonnelDto?> UpdateRolesAsync(
            Guid id,
            UpdatePersonnelRolesDto request)
        {
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelManageRoles);

            await EnsureCanAssignRolesAsync(request.RoleIds);
            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var entity = await _personnel.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return null;
                }

                var newRoleIds = await ValidateRolesAsync(
                    request.RoleIds);

                var currentRoles =
                    await _personnelRole.GetAllAsync(
                        x => x.PersonnelId == id);

                var currentRoleIds = currentRoles
                    .Select(x => x.RoleId)
                    .ToHashSet();

                var adminRole = await GetAdminRoleAsync();

                if (adminRole != null &&
                    currentRoleIds.Contains(adminRole.Id) &&
                    !newRoleIds.Contains(adminRole.Id))
                {
                    await EnsureAnotherAdminExistsAsync(entity);
                }

                var rolesToRemove = currentRoles
                    .Where(x => !newRoleIds.Contains(x.RoleId))
                    .ToList();

                var rolesToAdd = newRoleIds
                    .Where(x => !currentRoleIds.Contains(x))
                    .Select(roleId => new PersonnelRole
                    {
                        Id = Guid.NewGuid(),
                        PersonnelId = id,
                        RoleId = roleId,
                        CreatedDate = DateTime.UtcNow
                    })
                    .ToList();

                if (rolesToRemove.Count > 0)
                {
                    _personnelRole.DeleteRange(rolesToRemove);
                }

                if (rolesToAdd.Count > 0)
                {
                    await _personnelRole.AddRangeAsync(
                        rolesToAdd);
                }

                if (rolesToRemove.Count > 0 ||
                    rolesToAdd.Count > 0)
                {
                    _personnel.Update(entity);
                }

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return await MapAsync(entity);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        #endregion

        #region Update Status

        public async Task<PersonnelDto?> UpdateStatusAsync(
            Guid id,
            UpdatePersonnelStatusDto request)
        {
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelManageStatus);
            if (!request.IsActive.HasValue)
            {
                throw new ValidationException(
                    "IsActive is required.");
            }

            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var entity = await _personnel.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return null;
                }

                var newStatus = request.IsActive.Value;

                if (entity.IsActive != newStatus)
                {
                    if (!newStatus)
                    {
                        await EnsureAnotherAdminExistsAsync(
                            entity);

                        await RevokeAllSessionsAsync(id);
                    }

                    entity.IsActive = newStatus;

                    _personnel.Update(entity);

                    await _unitOfWork.SaveChangesAsync();
                }

                await _unitOfWork.CommitTransactionAsync();

                return await MapAsync(entity);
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
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelDelete);
            await _unitOfWork.BeginTransactionAsync(
    IsolationLevel.Serializable);

            try
            {
                var entity = await _personnel.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return false;
                }

                var hasTransport =
                    await _transport.AnyAsync(
                        x => x.AssignedUserId == id);

                if (hasTransport)
                {
                    throw new ConflictException(
                        "The personnel cannot be deleted " +
                        "because associated transport records exist.");
                }

                await EnsureAnotherAdminExistsAsync(entity);

                await RevokeAllSessionsAsync(id);

                var personnelRoles =
                    await _personnelRole.GetAllAsync(
                        x => x.PersonnelId == id);

                if (personnelRoles.Count > 0)
                {
                    _personnelRole.DeleteRange(personnelRoles);
                }

                entity.IsActive = false;

                _personnel.Delete(entity);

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

        #region Validation

        private static void ValidatePersonnel(
            string firstName,
            string lastName,
            TransportionWebApi.Entities.Enums.Gender? gender,
            DateTime? birthDay)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                errors.Add("First name is required.");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                errors.Add("Last name is required.");
            }

            if (gender.HasValue &&
                !Enum.IsDefined(gender.Value))
            {
                errors.Add("Invalid gender.");
            }

            if (birthDay.HasValue &&
                birthDay.Value.Date > DateTime.UtcNow.Date)
            {
                errors.Add(
                    "Birth date cannot be in the future.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        private async Task<List<Guid>> ValidateRolesAsync(
            List<Guid>? roleIds)
        {
            if (roleIds == null || roleIds.Count == 0)
            {
                throw new ValidationException(
                    "At least one role is required.");
            }

            if (roleIds.Any(x => x == Guid.Empty))
            {
                throw new ValidationException(
                    "Invalid role ID.");
            }

            var distinctRoleIds = roleIds
                .Distinct()
                .ToList();

            if (distinctRoleIds.Count != roleIds.Count)
            {
                throw new ValidationException(
                    "Duplicate roles are not allowed.");
            }

            var roles = await _role.GetAllAsync(x =>
                distinctRoleIds.Contains(x.Id) &&
                x.IsActive);

            if (roles.Count != distinctRoleIds.Count)
            {
                throw new ValidationException(
                    "One or more roles do not exist or are inactive.");
            }

            return distinctRoleIds;
        }

        private async Task ValidateUsernameAsync(
            string username,
            Guid? excludedPersonnelId = null)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ValidationException(
                    "Username is required.");
            }

            if (username.Length > 100)
            {
                throw new ValidationException(
                    "Username cannot exceed 100 characters.");
            }

            if (username.Any(char.IsWhiteSpace))
            {
                throw new ValidationException(
                    "Username cannot contain whitespace.");
            }

            var exists = await _personnel.AnyAsync(x =>
                x.Username == username &&
                (!excludedPersonnelId.HasValue ||
                    x.Id != excludedPersonnelId.Value));

            if (exists)
            {
                throw new ConflictException(
                    "Username already exists.");
            }
        }

        #endregion

        #region Admin Protection

        private async Task<Role?> GetAdminRoleAsync()
        {
            return await _role.GetAsync(x =>
                x.Code == RoleCodes.Admin &&
                x.IsActive);
        }

        private async Task EnsureAnotherAdminExistsAsync(
            Personnel entity)
        {
            if (!entity.IsActive ||
                string.IsNullOrWhiteSpace(entity.Username) ||
                string.IsNullOrWhiteSpace(entity.PasswordHash))
            {
                return;
            }

            var adminRole = await GetAdminRoleAsync();

            if (adminRole == null)
                return;

            var isAdmin = await _personnelRole.AnyAsync(x =>
                x.PersonnelId == entity.Id &&
                x.RoleId == adminRole.Id);

            if (!isAdmin)
                return;

            var otherAdminRoles =
                await _personnelRole.GetAllAsync(x =>
                    x.RoleId == adminRole.Id &&
                    x.PersonnelId != entity.Id);

            var otherAdminIds = otherAdminRoles
                .Select(x => x.PersonnelId)
                .Distinct()
                .ToList();

            var anotherAdminExists =
                await _personnel.AnyAsync(x =>
                    otherAdminIds.Contains(x.Id) &&
                    x.IsActive &&
                    x.Username != null &&
                    x.Username != "" &&
                    x.PasswordHash != null &&
                    x.PasswordHash != "");

            if (!anotherAdminExists)
            {
                throw new ConflictException(
                    "The last active administrator account " +
                    "cannot be removed or deactivated.");
            }
        }

        #endregion

        #region Session Management

        private async Task RevokeAllSessionsAsync(
            Guid personnelId)
        {
            var tokens = await _refreshToken.GetAllAsync(x =>
                x.PersonnelId == personnelId &&
                x.RevokedDate == null);

            var now = DateTime.UtcNow;

            foreach (var token in tokens)
            {
                token.RevokedDate = now;

                _refreshToken.Update(token);
            }
        }

        #endregion

        #region Mapping

        private async Task<PersonnelDto> MapAsync(
            Personnel entity)
        {
            var result = await MapListAsync(
                new List<Personnel> { entity });

            return result[0];
        }

        private async Task<List<PersonnelDto>> MapListAsync(
            List<Personnel> personnels)
        {
            if (personnels.Count == 0)
                return new List<PersonnelDto>();

            var personnelIds = personnels
                .Select(x => x.Id)
                .ToList();

            var personnelRoles =
                await _personnelRole.GetAllAsync(x =>
                    personnelIds.Contains(x.PersonnelId));

            var roleIds = personnelRoles
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            var roles = await _role.GetAllAsync(x =>
                roleIds.Contains(x.Id));

            var roleDictionary = roles.ToDictionary(
                x => x.Id);

            var personnelRoleLookup =
                personnelRoles.ToLookup(
                    x => x.PersonnelId);

            return personnels.Select(entity =>
            {
                var assignedRoles =
                    personnelRoleLookup[entity.Id]
                        .Where(x =>
                            roleDictionary.ContainsKey(x.RoleId))
                        .Select(x =>
                            MapRole(roleDictionary[x.RoleId]))
                        .OrderBy(x => x.Name)
                        .ToList();

                return Map(entity, assignedRoles);
            })
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.Id)
            .ToList();
        }

        private static PersonnelDto Map(
            Personnel entity,
            List<RoleDto> roles)
        {
            return new PersonnelDto
            {
                Id = entity.Id,

                FirstName = entity.FirstName,
                LastName = entity.LastName,

                GovernmentId = entity.GovernmentId,
                PassportNo = entity.PassportNo,
                Gender = entity.Gender,
                BirthDay = entity.BirthDay,

                DialCode = entity.DialCode,
                Telephone = entity.Telephone,
                Mail = entity.Mail,
                Title = entity.Title,

                Username = entity.Username,
                IsActive = entity.IsActive,

                HasLoginAccount =
                    !string.IsNullOrWhiteSpace(entity.Username) &&
                    !string.IsNullOrWhiteSpace(entity.PasswordHash),

                LastLoginDate = entity.LastLoginDate,
                FailedLoginCount = entity.FailedLoginCount,
                LockoutEndDate = entity.LockoutEndDate,
                MustChangePassword = entity.MustChangePassword,
                PasswordChangedDate = entity.PasswordChangedDate,

                Roles = roles,

                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy,
                PreferredLanguage = entity.PreferredLanguage
            };
        }

        private static RoleDto MapRole(Role entity)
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

        #endregion

        #region Helpers

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        #endregion
        public async Task<PersonnelDto?> UpdateAccountAsync(
    Guid id,
    UpdatePersonnelAccountDto request)
        {
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelManageAccount);
            var username = Normalize(request.Username);

            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ValidationException(
                    "Username is required.");
            }

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var entity = await _personnel.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();

                    return null;
                }

                await ValidateUsernameAsync(username, id);

                var hasUsername =
                    !string.IsNullOrWhiteSpace(entity.Username);

                var hasPassword =
                    !string.IsNullOrWhiteSpace(entity.PasswordHash);

                if (hasUsername != hasPassword)
                {
                    throw new ConflictException(
                        "Personnel login account is inconsistent.");
                }

                var hasLoginAccount =
                    hasUsername && hasPassword;

                var now = DateTime.UtcNow;

                if (!hasLoginAccount)
                {
                    // Yeni giriş hesabı oluşturuluyor.

                    if (string.IsNullOrWhiteSpace(request.Password))
                    {
                        throw new ValidationException(
                            "Password is required when creating " +
                            "a login account.");
                    }

                    _passwordService.ValidatePassword(
                        request.Password);

                    entity.Username = username;

                    entity.PasswordHash =
                        _passwordService.HashPassword(
                            request.Password);

                    entity.MustChangePassword = true;

                    entity.PasswordChangedDate = now;

                    entity.FailedLoginCount = 0;

                    entity.LockoutEndDate = null;
                }
                else
                {
                    // Mevcut giriş hesabı güncelleniyor.

                    if (request.Password != null)
                    {
                        throw new ValidationException(
                            "Use the reset password operation " +
                            "to change an existing password.");
                    }

                    var usernameChanged = !string.Equals(
                        entity.Username,
                        username,
                        StringComparison.Ordinal);

                    if (!usernameChanged)
                    {
                        await _unitOfWork.CommitTransactionAsync();

                        return await MapAsync(entity);
                    }

                    entity.Username = username;

                    await RevokeAllSessionsAsync(entity.Id);
                }

                _personnel.Update(entity);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return await MapAsync(entity);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
        public async Task<PersonnelDto?> ResetPasswordAsync(
    Guid id,
    ResetPersonnelPasswordDto request)
        {
            await EnsureCanManagePersonnelAsync(
    id,
    PermissionCodes.PersonnelResetPassword);
            if (request.NewPassword != request.ConfirmPassword)
            {
                throw new ValidationException(
                    "Passwords do not match.");
            }

            _passwordService.ValidatePassword(
                request.NewPassword);

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var entity = await _personnel.GetByIdAsync(id);

                if (entity == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();

                    return null;
                }

                var hasLoginAccount =
                    !string.IsNullOrWhiteSpace(entity.Username) &&
                    !string.IsNullOrWhiteSpace(entity.PasswordHash);

                if (!hasLoginAccount)
                {
                    throw new BusinessException(
                        "Personnel does not have a login account.");
                }

                var samePassword =
                    _passwordService.VerifyPassword(
                        request.NewPassword,
                        entity.PasswordHash!);

                if (samePassword)
                {
                    throw new ValidationException(
                        "New password must be different " +
                        "from the current password.");
                }

                entity.PasswordHash =
                    _passwordService.HashPassword(
                        request.NewPassword);

                entity.PasswordChangedDate =
                    DateTime.UtcNow;

                entity.MustChangePassword = true;

                entity.FailedLoginCount = 0;

                entity.LockoutEndDate = null;

                _personnel.Update(entity);

                await RevokeAllSessionsAsync(entity.Id);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return await MapAsync(entity);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }

        private async Task EnsurePersonnelPermissionAsync(
    string permissionCode)
        {
            if (!await _currentUserService
                .HasPermissionAsync(permissionCode))
            {
                throw new ForbiddenException(
                    "You do not have permission to manage personnel.");
            }

            if (!await _currentUserService.IsInRoleAsync(RoleCodes.Admin) &&
                !await _currentUserService.IsInRoleAsync(RoleCodes.Manager))
            {
                throw new ForbiddenException(
                    "Personnel management is not allowed.");
            }
        }

        private async Task EnsureCanManagePersonnelAsync(
    Guid personnelId,
    string permissionCode)
        {
            await EnsurePersonnelPermissionAsync(permissionCode);

            if (_currentUserService.PersonnelId == personnelId)
            {
                throw new ForbiddenException(
                    "You cannot manage your own account using this operation.");
            }

            if (await _currentUserService.IsInRoleAsync(RoleCodes.Admin))
                return;

            var personnelRoles =
                await _personnelRole.GetAllAsync(x =>
                    x.PersonnelId == personnelId);

            var roleIds = personnelRoles
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            await EnsureCanAssignRolesAsync(roleIds);
        }
        private async Task EnsureCanAssignRolesAsync(
    IEnumerable<Guid> roleIds)
        {
            if (await _currentUserService.IsInRoleAsync(RoleCodes.Admin))
                return;

            var ids = roleIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                throw new ForbiddenException(
                    "Personnel role is required.");
            }

            var roles = await _role.GetAllAsync(x =>
                ids.Contains(x.Id));

            if (roles.Count() != ids.Count ||
                roles.Any(x =>
                    !x.IsActive ||
                    !x.IsSystemRole ||
                    x.Code != RoleCodes.Personnel))
            {
                throw new ForbiddenException(
                    "You can only manage personnel with the Personnel role.");
            }
        }

        public async Task<PagedResult<PersonnelDto>> GetPagedAsync(
    PersonnelListRequest request,
    CancellationToken cancellationToken = default)
        {
            if (request.RoleId == Guid.Empty)
                throw new ValidationException("Invalid RoleId.");

            var search = Normalize(request.Search);
            var sortBy = request.SortBy?.Trim().ToLowerInvariant();

            var personnelIds = new List<Guid>();

            if (request.RoleId.HasValue)
            {
                var roleAssignments =
                    await _personnelRole.GetAllAsync(
                        x => x.RoleId == request.RoleId.Value);

                personnelIds = roleAssignments
                    .Select(x => x.PersonnelId)
                    .Distinct()
                    .ToList();
            }

            IOrderedQueryable<Personnel> Sort<TKey>(
                IQueryable<Personnel> query,
                Expression<Func<Personnel, TKey>> key)
                => request.SortDescending
                    ? query.OrderByDescending(key)
                    : query.OrderBy(key);

            var result = await _personnel.GetPagedAsync(
                request,
                query => sortBy switch
                {
                    "firstname" => Sort(query, x => x.FirstName),

                    "lastname" => Sort(query, x => x.LastName),

                    "fullname" => Sort(query,
                        x => x.FirstName + " " + x.LastName),

                    "username" => Sort(query, x => x.Username),

                    "mail" => Sort(query, x => x.Mail),

                    "title" => Sort(query, x => x.Title),

                    "isactive" => Sort(query, x => x.IsActive),

                    "lastlogindate" => Sort(query, x => x.LastLoginDate),

                    "mustchangepassword" => Sort(query,
                        x => x.MustChangePassword),

                    null or "" or "createddate" =>
                        Sort(query, x => x.CreatedDate),

                    _ => throw new ValidationException("Invalid SortBy.")
                },
                x =>
                    (!request.RoleId.HasValue ||
                        personnelIds.Contains(x.Id))
                    &&
                    (!request.IsActive.HasValue ||
                        x.IsActive == request.IsActive.Value)
                    &&
                    (!request.MustChangePassword.HasValue ||
                        x.MustChangePassword ==
                            request.MustChangePassword.Value)
                    &&
                    (search == null ||
                        x.FirstName.Contains(search) ||
                        x.LastName.Contains(search) ||
                        (x.FirstName + " " + x.LastName).Contains(search) ||
                        (x.Username != null &&
                            x.Username.Contains(search)) ||
                        (x.Mail != null &&
                            x.Mail.Contains(search)) ||
                        (x.Telephone != null &&
                            x.Telephone.Contains(search)) ||
                        (x.GovernmentId != null &&
                            x.GovernmentId.Contains(search))),
                cancellationToken);

            var mappedItems = await MapListAsync(result.Items);

            var mappedDictionary = mappedItems.ToDictionary(x => x.Id);

            var orderedItems = result.Items
                .Select(x => mappedDictionary[x.Id])
                .ToList();

            return result.WithItems(orderedItems);
        }

    }
}