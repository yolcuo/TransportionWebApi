using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace TransportionWebApi.API.Authorization
{
    public class PermissionPolicyProvider
        : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(
            IOptions<AuthorizationOptions> options)
            : base(options)
        {
        }

        public override Task<AuthorizationPolicy?>
            GetPolicyAsync(string policyName)
        {
            if (!policyName.StartsWith(
                PermissionPolicyNames.Prefix,
                StringComparison.Ordinal))
            {
                return base.GetPolicyAsync(policyName);
            }

            var permissionCode = policyName[
                PermissionPolicyNames.Prefix.Length..];

            var policy = new AuthorizationPolicyBuilder(
                    JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .AddRequirements(
                    new PermissionRequirement(
                        permissionCode))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(
                policy);
        }
    }
}