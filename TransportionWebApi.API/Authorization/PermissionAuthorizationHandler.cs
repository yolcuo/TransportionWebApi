using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using TransportionWebApi.BL.Interfaces;

namespace TransportionWebApi.API.Authorization
{
    public class PermissionAuthorizationHandler
        : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionAuthorizationService
            _permissionAuthorizationService;

        public PermissionAuthorizationHandler(
            IPermissionAuthorizationService
                permissionAuthorizationService)
        {
            _permissionAuthorizationService =
                permissionAuthorizationService;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                context.Fail();

                return;
            }

            var personnelIdClaim = context.User
                .FindFirst(JwtRegisteredClaimNames.Sub)?
                .Value;

            if (!Guid.TryParse(
                    personnelIdClaim,
                    out var personnelId) ||
                personnelId == Guid.Empty)
            {
                context.Fail();

                return;
            }

            var hasPermission =
                await _permissionAuthorizationService
                    .HasPermissionAsync(
                        personnelId,
                        requirement.PermissionCode);

            if (!hasPermission)
            {
                context.Fail();

                return;
            }

            context.Succeed(requirement);
        }
    }
}