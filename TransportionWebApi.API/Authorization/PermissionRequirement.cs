using Microsoft.AspNetCore.Authorization;

namespace TransportionWebApi.API.Authorization
{
    public class PermissionRequirement
        : IAuthorizationRequirement
    {
        public string PermissionCode { get; }

        public PermissionRequirement(
            string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
            {
                throw new ArgumentException(
                    "Permission code is required.",
                    nameof(permissionCode));
            }

            PermissionCode = permissionCode.Trim();
        }
    }
}