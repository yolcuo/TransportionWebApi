using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Core.Interfaces;

namespace TransportionWebApi.API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly IPermissionAuthorizationService
            _permissionAuthorizationService;

        private readonly IGenericRepository<PersonnelRole>
            _personnelRole;

        private readonly IGenericRepository<Role> _role;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor,
            IPermissionAuthorizationService permissionAuthorizationService,
            IGenericRepository<PersonnelRole> personnelRole,
            IGenericRepository<Role> role)
        {
            _httpContextAccessor = httpContextAccessor;
            _permissionAuthorizationService = permissionAuthorizationService;
            _personnelRole = personnelRole;
            _role = role;
        }

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?
                .User.Identity?.IsAuthenticated == true;

        public Guid? PersonnelId =>
            GetGuidClaim(JwtRegisteredClaimNames.Sub);

        public Guid? SessionId =>
            GetGuidClaim(CustomClaimTypes.SessionId);

        public string? Username =>
            IsAuthenticated
                ? _httpContextAccessor.HttpContext?
                    .User.FindFirst(JwtRegisteredClaimNames.UniqueName)?
                    .Value
                : null;

        public async Task<bool> HasPermissionAsync(
            string permissionCode)
        {
            if (!IsAuthenticated || !PersonnelId.HasValue)
                return false;

            return await _permissionAuthorizationService
                .HasPermissionAsync(
                    PersonnelId.Value,
                    permissionCode);
        }

        public async Task<bool> IsInRoleAsync(string roleCode)
        {
            if (!IsAuthenticated ||
                !PersonnelId.HasValue ||
                string.IsNullOrWhiteSpace(roleCode))
            {
                return false;
            }

            var personnelId = PersonnelId.Value;

            var personnelRoles =
                await _personnelRole.GetAllAsync(x =>
                    x.PersonnelId == personnelId);

            var roleIds = personnelRoles
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            if (roleIds.Count == 0)
                return false;

            var normalizedRoleCode = roleCode.Trim()
                .ToUpperInvariant();

            return await _role.AnyAsync(x =>
                roleIds.Contains(x.Id) &&
                x.IsActive &&
                x.Code == normalizedRoleCode);
        }

        private Guid? GetGuidClaim(string claimType)
        {
            if (!IsAuthenticated)
                return null;

            var value = _httpContextAccessor.HttpContext?
                .User.FindFirst(claimType)?.Value;

            return Guid.TryParse(value, out var result) &&
                   result != Guid.Empty
                ? result
                : null;
        }
    }
}