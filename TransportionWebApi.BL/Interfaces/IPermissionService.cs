using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Permission;

namespace TransportionWebApi.BL.Interfaces
{
    public interface IPermissionService
    {
        Task<PermissionDto?> GetByIdAsync(Guid id);

        Task<List<PermissionDto>> GetAllAsync(
            string? module = null,
            bool? isActive = null,
            string? search = null);

        Task<PagedResult<PermissionDto>> GetPagedAsync(
    PermissionListRequest request,
    CancellationToken cancellationToken = default);
    }
}