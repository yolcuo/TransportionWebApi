using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Role;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IGenericRepository<Personnel> _personnelRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RoleService(
            IGenericRepository<Role> roleRepository,
            IGenericRepository<Personnel> personnelRepository,
            IUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _personnelRepository = personnelRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RoleDto?> GetByIdAsync(Guid id)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return null;

            return MapToDto(role);
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return roles
                .OrderBy(x => x.Name)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<RoleDto> AddAsync(
            CreateRoleDto request)
        {
            var name = ValidateName(request.Name);

            var exists = await _roleRepository.AnyAsync(
                x => x.Name == name);

            if (exists)
            {
                throw new ConflictException(
                    "A role with the same name already exists.");
            }

            var role = new Role
            {
                Name = name,
                CreatedDate = DateTime.UtcNow
            };

            await _roleRepository.AddAsync(role);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(role);
        }

        public async Task<RoleDto?> UpdateAsync(
            Guid id,
            UpdateRoleDto request)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return null;

            var name = ValidateName(request.Name);

            var exists = await _roleRepository.AnyAsync(
                x => x.Name == name && x.Id != id);

            if (exists)
            {
                throw new ConflictException(
                    "A role with the same name already exists.");
            }

            role.Name = name;

            _roleRepository.Update(role);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(role);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return false;

            var hasPersonnel = await _personnelRepository.AnyAsync(
                x => x.RoleId == id);

            if (hasPersonnel)
            {
                throw new ConflictException(
                    "The role cannot be deleted because it is assigned to personnel.");
            }

            _roleRepository.Delete(role);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static string ValidateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ValidationException(
                    "Role name is required.");
            }

            name = name.Trim();

            if (name.Length > 100)
            {
                throw new ValidationException(
                    "Role name cannot exceed 100 characters.");
            }

            return name;
        }

        private static RoleDto MapToDto(Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                CreatedDate = role.CreatedDate,
                CreatedBy = role.CreatedBy,
                UpdatedDate = role.UpdatedDate,
                UpdatedBy = role.UpdatedBy
            };
        }
    }
}