using Microsoft.AspNetCore.Authorization;

namespace TransportionWebApi.API.Authorization
{
    [AttributeUsage(
        AttributeTargets.Method,
        AllowMultiple = false,
        Inherited = true)]
    public sealed class DynamicPermissionAttribute
        : AuthorizeAttribute
    {
    }
}