namespace TransportionWebApi.BL.Interfaces
{
    public interface IPermissionAuthorizationService
    {
        Task<bool> HasPermissionAsync(
            Guid personnelId,
            string permissionCode);

        Task<HashSet<string>> GetPermissionsAsync(
            Guid personnelId);
    }
}