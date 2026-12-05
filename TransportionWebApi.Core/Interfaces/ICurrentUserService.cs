namespace TransportionWebApi.Core.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? PersonnelId { get; }

        Guid? SessionId { get; }

        string? Username { get; }

        bool IsAuthenticated { get; }

        Task<bool> HasPermissionAsync(string permissionCode);

        Task<bool> IsInRoleAsync(string roleCode);
    }
}