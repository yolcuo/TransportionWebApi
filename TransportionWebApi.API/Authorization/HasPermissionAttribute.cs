using Microsoft.AspNetCore.Authorization;

namespace TransportionWebApi.API.Authorization
{
    [AttributeUsage(
        AttributeTargets.Class |
        AttributeTargets.Method,
        AllowMultiple = true,
        Inherited = true)]
    public sealed class HasPermissionAttribute
        : AuthorizeAttribute
    {
        public HasPermissionAttribute(
            string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
            {
                throw new ArgumentException(
                    "Permission code is required.",
                    nameof(permissionCode));
            }

            Policy =
                PermissionPolicyNames.Prefix +
                permissionCode.Trim();
        }
    }
}