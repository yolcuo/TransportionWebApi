using Microsoft.Extensions.Options;
using System.Data;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Auth;
using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class AuthService : IAuthService
    {
        private const string InvalidCredentialsMessage =
            "Invalid username or password.";

        private const string InvalidSessionMessage =
            "Invalid or expired session.";

        private readonly IGenericRepository<Personnel> _personnel;
        private readonly IGenericRepository<Role> _role;
        private readonly IGenericRepository<PersonnelRole> _personnelRole;
        private readonly IGenericRepository<Permission> _permission;
        private readonly IGenericRepository<RolePermission> _rolePermission;
        private readonly IGenericRepository<RefreshToken> _refreshToken;

        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly AuthOptions _options;

        public AuthService(
            IGenericRepository<Personnel> personnel,
            IGenericRepository<Role> role,
            IGenericRepository<PersonnelRole> personnelRole,
            IGenericRepository<Permission> permission,
            IGenericRepository<RolePermission> rolePermission,
            IGenericRepository<RefreshToken> refreshToken,
            IPasswordService passwordService,
            ITokenService tokenService,
            IUnitOfWork unitOfWork,
            IOptions<AuthOptions> options)
        {
            _personnel = personnel;
            _role = role;
            _personnelRole = personnelRole;
            _permission = permission;
            _rolePermission = rolePermission;
            _refreshToken = refreshToken;

            _passwordService = passwordService;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;

            _options = options.Value;

            if (_options.MaxFailedLoginAttempts < 1 ||
                _options.LockoutDurationMinutes < 1)
            {
                throw new InvalidOperationException(
                    "Authentication configuration is invalid.");
            }
        }

        // Aşağıdaki metotlar buraya eklenecek.
        public async Task<AuthenticationResult> LoginAsync(
    LoginDto request,
    string? ipAddress,
    string? userAgent)
        {
            var username = request.Username?.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(request.Password))
            {
                throw new UnauthorizedException(
                    InvalidCredentialsMessage);
            }

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var personnel = await _personnel.GetAsync(x =>
                    x.Username == username);

                if (!HasActiveAccount(personnel))
                {
                    throw new UnauthorizedException(
                        InvalidCredentialsMessage);
                }

                var now = DateTime.UtcNow;

                if (personnel!.LockoutEndDate.HasValue &&
                    personnel.LockoutEndDate.Value > now)
                {
                    throw new UnauthorizedException(
                        InvalidCredentialsMessage);
                }

                // Önceki hesap kilidinin süresi dolmuşsa temizle.

                if (personnel.LockoutEndDate.HasValue)
                {
                    personnel.FailedLoginCount = 0;
                    personnel.LockoutEndDate = null;
                }

                var passwordValid =
                    _passwordService.VerifyPassword(
                        request.Password,
                        personnel.PasswordHash!);

                if (!passwordValid)
                {
                    personnel.FailedLoginCount++;

                    if (personnel.FailedLoginCount >=
                        _options.MaxFailedLoginAttempts)
                    {
                        personnel.LockoutEndDate =
                            now.AddMinutes(
                                _options.LockoutDurationMinutes);
                    }

                    _personnel.Update(personnel);

                    await _unitOfWork.SaveChangesAsync();

                    await _unitOfWork.CommitTransactionAsync();

                    throw new UnauthorizedException(
                        InvalidCredentialsMessage);
                }

                // Başarılı giriş.

                personnel.FailedLoginCount = 0;
                personnel.LockoutEndDate = null;
                personnel.LastLoginDate = now;

                if (_passwordService.NeedsRehash(
                    personnel.PasswordHash!))
                {
                    personnel.PasswordHash =
                        _passwordService.HashPassword(
                            request.Password);
                }

                _personnel.Update(personnel);

                var sessionId = Guid.NewGuid();

                var refreshToken =
                    _tokenService.GenerateRefreshToken();

                var tokenEntity = new RefreshToken
                {
                    Id = Guid.NewGuid(),

                    PersonnelId = personnel.Id,
                    SessionId = sessionId,

                    TokenHash = refreshToken.TokenHash,
                    ExpirationDate = refreshToken.ExpirationDate,

                    CreatedByIp = LimitLength(ipAddress, 45),
                    UserAgent = LimitLength(userAgent, 1000),

                    CreatedDate = now,
                    CreatedBy = personnel.Id,

                    IsDeleted = false
                };

                await _refreshToken.AddAsync(tokenEntity);

                await _unitOfWork.SaveChangesAsync();

                var result = await BuildAuthenticationResultAsync(
                    personnel,
                    sessionId,
                    refreshToken);

                await _unitOfWork.CommitTransactionAsync();

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
        public async Task<AuthenticationResult> RefreshAsync(
    string refreshToken,
    string? ipAddress,
    string? userAgent)
        {
            string tokenHash;

            try
            {
                tokenHash =
                    _tokenService.HashRefreshToken(refreshToken);
            }
            catch (ArgumentException)
            {
                throw new UnauthorizedException(
                    InvalidSessionMessage);
            }

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var existingToken =
                    await _refreshToken.GetAsync(x =>
                        x.TokenHash == tokenHash);

                if (existingToken == null)
                {
                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                var now = DateTime.UtcNow;

                // Daha önce kullanılmış token tekrar gönderilmiş.

                if (existingToken.RevokedDate.HasValue)
                {
                    if (existingToken.ReplacedByTokenId.HasValue)
                    {
                        await RevokeSessionAsync(
                            existingToken.PersonnelId,
                            existingToken.SessionId,
                            ipAddress);

                        await _unitOfWork.SaveChangesAsync();

                        await _unitOfWork.CommitTransactionAsync();
                    }

                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                if (existingToken.ExpirationDate <= now)
                {
                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                var personnel = await _personnel.GetByIdAsync(
                    existingToken.PersonnelId);

                if (!HasActiveAccount(personnel))
                {
                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                // 1. Eski token'ı iptal et.

                existingToken.RevokedDate = now;
                existingToken.RevokedByIp =
                    LimitLength(ipAddress, 45);

                _refreshToken.Update(existingToken);

                await _unitOfWork.SaveChangesAsync();

                // 2. Yeni token oluştur.

                var newRefreshToken =
                    _tokenService.GenerateRefreshToken();

                var newTokenEntity = new RefreshToken
                {
                    Id = Guid.NewGuid(),

                    PersonnelId = personnel!.Id,
                    SessionId = existingToken.SessionId,

                    TokenHash = newRefreshToken.TokenHash,

                    ExpirationDate =
                        newRefreshToken.ExpirationDate,

                    CreatedByIp = LimitLength(ipAddress, 45),
                    UserAgent = LimitLength(userAgent, 1000),

                    CreatedDate = now,
                    CreatedBy = personnel.Id,

                    IsDeleted = false
                };

                await _refreshToken.AddAsync(newTokenEntity);

                await _unitOfWork.SaveChangesAsync();

                // 3. Eski ve yeni token ilişkisini oluştur.

                existingToken.ReplacedByTokenId =
                    newTokenEntity.Id;

                _refreshToken.Update(existingToken);

                await _unitOfWork.SaveChangesAsync();

                var result = await BuildAuthenticationResultAsync(
                    personnel,
                    existingToken.SessionId,
                    newRefreshToken);

                await _unitOfWork.CommitTransactionAsync();

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
        public async Task LogoutAsync(
    Guid personnelId,
    Guid sessionId,
    string? ipAddress)
        {
            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                await RevokeSessionAsync(
                    personnelId,
                    sessionId,
                    ipAddress);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
        public async Task<CurrentUserDto> GetCurrentUserAsync(
    Guid personnelId)
        {
            var personnel =
                await _personnel.GetByIdAsync(personnelId);

            if (!HasActiveAccount(personnel))
            {
                throw new UnauthorizedException(
                    InvalidSessionMessage);
            }

            var personnelRoles =
                await _personnelRole.GetAllAsync(x =>
                    x.PersonnelId == personnelId);

            var roleIds = personnelRoles
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            var roles = await _role.GetAllAsync(x =>
                roleIds.Contains(x.Id) &&
                x.IsActive);

            var activeRoleIds = roles
                .Select(x => x.Id)
                .ToList();

            var rolePermissions =
                await _rolePermission.GetAllAsync(x =>
                    activeRoleIds.Contains(x.RoleId));

            var permissionIds = rolePermissions
                .Select(x => x.PermissionId)
                .Distinct()
                .ToList();

            var permissions =
                await _permission.GetAllAsync(x =>
                    permissionIds.Contains(x.Id) &&
                    x.IsActive);

            return new CurrentUserDto
            {
                Id = personnel!.Id,

                FirstName = personnel.FirstName,
                LastName = personnel.LastName,

                Username = personnel.Username!,

                Mail = personnel.Mail,
                Title = personnel.Title,

                MustChangePassword =
                    personnel.MustChangePassword,

                Roles = roles
                    .OrderBy(x => x.Name)
                    .Select(MapRole)
                    .ToList(),

                Permissions = permissions
                    .Select(x => x.Code)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList(),
                PreferredLanguage = SupportedLanguages.Normalize(
    personnel.PreferredLanguage)
    ?? SupportedLanguages.Default
            };
        }
        public async Task ChangePasswordAsync(
    Guid personnelId,
    Guid sessionId,
    ChangePasswordDto request,
    string? ipAddress)
        {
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
                var session = await ValidateSessionAsync(
                    personnelId,
                    sessionId);

                if (!session.IsValid)
                {
                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                var personnel =
                    await _personnel.GetByIdAsync(personnelId);

                if (!HasActiveAccount(personnel))
                {
                    throw new UnauthorizedException(
                        InvalidSessionMessage);
                }

                var passwordValid =
                    _passwordService.VerifyPassword(
                        request.CurrentPassword,
                        personnel!.PasswordHash!);

                if (!passwordValid)
                {
                    throw new ValidationException(
                        "Current password is incorrect.");
                }

                var samePassword =
                    _passwordService.VerifyPassword(
                        request.NewPassword,
                        personnel.PasswordHash!);

                if (samePassword)
                {
                    throw new ValidationException(
                        "New password must be different " +
                        "from the current password.");
                }

                personnel.PasswordHash =
                    _passwordService.HashPassword(
                        request.NewPassword);

                personnel.PasswordChangedDate =
                    DateTime.UtcNow;

                personnel.MustChangePassword = false;

                personnel.FailedLoginCount = 0;
                personnel.LockoutEndDate = null;

                personnel.UpdatedBy = personnel.Id;

                _personnel.Update(personnel);

                await RevokeAllSessionsAsync(
                    personnel.Id,
                    ipAddress);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
        public async Task<SessionValidationResult>
    ValidateSessionAsync(
        Guid personnelId,
        Guid sessionId)
        {
            if (personnelId == Guid.Empty ||
                sessionId == Guid.Empty)
            {
                return new SessionValidationResult
                {
                    IsValid = false
                };
            }

            var personnel =
                await _personnel.GetByIdAsync(personnelId);

            if (!HasActiveAccount(personnel))
            {
                return new SessionValidationResult
                {
                    IsValid = false
                };
            }

            var now = DateTime.UtcNow;

            var sessionExists =
                await _refreshToken.AnyAsync(x =>
                    x.PersonnelId == personnelId &&
                    x.SessionId == sessionId &&
                    x.RevokedDate == null &&
                    x.ExpirationDate > now);

            return new SessionValidationResult
            {
                IsValid = sessionExists,

                MustChangePassword =
                    personnel!.MustChangePassword
            };
        }
        private static bool HasActiveAccount(
    Personnel? personnel)
        {
            return personnel != null &&
                   personnel.IsActive &&
                   !personnel.IsDeleted &&
                   !string.IsNullOrWhiteSpace(
                       personnel.Username) &&
                   !string.IsNullOrWhiteSpace(
                       personnel.PasswordHash);
        }
        private async Task<AuthenticationResult>
    BuildAuthenticationResultAsync(
        Personnel personnel,
        Guid sessionId,
        RefreshTokenResult refreshToken)
        {
            var accessToken =
                _tokenService.GenerateAccessToken(
                    personnel,
                    sessionId);

            var currentUser =
                await GetCurrentUserAsync(personnel.Id);

            return new AuthenticationResult
            {
                AccessToken = accessToken.Token,

                AccessTokenExpirationDate =
                    accessToken.ExpirationDate,

                RefreshToken = refreshToken.Token,

                RefreshTokenExpirationDate =
                    refreshToken.ExpirationDate,

                SessionId = sessionId,

                User = currentUser
            };
        }
        private async Task RevokeSessionAsync(
            Guid personnelId,
            Guid sessionId,
            string? ipAddress)
        {
            var tokens = await _refreshToken.GetAllAsync(x =>
                x.PersonnelId == personnelId &&
                x.SessionId == sessionId &&
                x.RevokedDate == null);

            var now = DateTime.UtcNow;

            foreach (var token in tokens)
            {
                token.RevokedDate = now;

                token.RevokedByIp =
                    LimitLength(ipAddress, 45);

                _refreshToken.Update(token);
            }
        }
        private async Task RevokeAllSessionsAsync(
            Guid personnelId,
            string? ipAddress)
        {
            var tokens = await _refreshToken.GetAllAsync(x =>
                x.PersonnelId == personnelId &&
                x.RevokedDate == null);

            var now = DateTime.UtcNow;

            foreach (var token in tokens)
            {
                token.RevokedDate = now;

                token.RevokedByIp =
                    LimitLength(ipAddress, 45);

                _refreshToken.Update(token);
            }
        }
        private static RoleDto MapRole(Role role)
        {
            return new RoleDto
            {
                Id = role.Id,

                Name = role.Name,
                Code = role.Code,
                Description = role.Description,

                IsActive = role.IsActive,
                IsSystemRole = role.IsSystemRole,

                CreatedDate = role.CreatedDate,
                CreatedBy = role.CreatedBy,

                UpdatedDate = role.UpdatedDate,
                UpdatedBy = role.UpdatedBy
            };
        }
        private static string? LimitLength(
    string? value,
    int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Length <= maxLength
                ? value
                : value.Substring(0, maxLength);
        }
    }
}