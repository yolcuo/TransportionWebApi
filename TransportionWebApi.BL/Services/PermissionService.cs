using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Permission;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IGenericRepository<Permission>
            _permission;

        public PermissionService(
            IGenericRepository<Permission> permission)
        {
            _permission = permission;
        }

        #region Get

        public async Task<PermissionDto?> GetByIdAsync(
            Guid id)
        {
            var entity =
                await _permission.GetByIdAsync(id);

            if (entity == null)
                return null;

            return Map(entity);
        }

        public async Task<List<PermissionDto>> GetAllAsync(
            string? module = null,
            bool? isActive = null,
            string? search = null)
        {
            module = Normalize(module);
            search = Normalize(search);

            var permissions =
                await _permission.GetAllAsync(x =>
                    (module == null ||
                        x.Module == module)
                    &&
                    (!isActive.HasValue ||
                        x.IsActive == isActive.Value)
                    &&
                    (search == null ||
                        x.Name.Contains(search) ||
                        x.Code.Contains(search) ||
                        x.Module.Contains(search) ||
                        (x.Description != null &&
                            x.Description.Contains(search))));

            return permissions
                .Select(Map)
                .OrderBy(x => x.Module)
                .ThenBy(x => x.Name)
                .ThenBy(x => x.Id)
                .ToList();
        }

        #endregion

        #region Mapping

        private static PermissionDto Map(
            Permission entity)
        {
            return new PermissionDto
            {
                Id = entity.Id,

                Name = entity.Name,
                Code = entity.Code,
                Module = entity.Module,
                Description = entity.Description,

                IsActive = entity.IsActive,

                CreatedDate = entity.CreatedDate,
                UpdatedDate = entity.UpdatedDate,
                CreatedBy = entity.CreatedBy,
                UpdatedBy = entity.UpdatedBy
            };
        }

        #endregion

        #region Helpers

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        #endregion
    }
}