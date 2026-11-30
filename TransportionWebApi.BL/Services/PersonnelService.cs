using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.DTOs.Personnel;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services
{
    public class PersonnelService : IPersonnelService
    {
        private readonly IGenericRepository<Personnel> _personnelRepository;
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IGenericRepository<Transport> _transportRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PersonnelService(
            IGenericRepository<Personnel> personnelRepository,
            IGenericRepository<Role> roleRepository,
            IGenericRepository<Transport> transportRepository,
            IUnitOfWork unitOfWork)
        {
            _personnelRepository = personnelRepository;
            _roleRepository = roleRepository;
            _transportRepository = transportRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PersonnelDto?> GetByIdAsync(Guid id)
        {
            var personnel = await _personnelRepository
                .GetByIdAsync(id);

            if (personnel == null)
                return null;

            var role = await _roleRepository
                .GetByIdAsync(personnel.RoleId);

            return MapToDto(
                personnel,
                role?.Name ?? string.Empty);
        }

        public async Task<List<PersonnelDto>> GetAllAsync()
        {
            var personnels = await _personnelRepository
                .GetAllAsync();

            var roleIds = personnels
                .Select(x => x.RoleId)
                .Distinct()
                .ToList();

            var roles = await _roleRepository
                .GetAllAsync(x => roleIds.Contains(x.Id));

            var roleDictionary = roles.ToDictionary(
                x => x.Id,
                x => x.Name);

            return personnels
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .Select(x => MapToDto(
                    x,
                    roleDictionary.GetValueOrDefault(
                        x.RoleId,
                        string.Empty)))
                .ToList();
        }

        public async Task<PersonnelDto> AddAsync(
            CreatePersonnelDto request)
        {
            ValidatePersonnel(
                request.FirstName,
                request.LastName,
                request.Gender,
                request.BirthDay,
                request.RoleId);

            var role = await GetRoleAsync(request.RoleId);

            var personnel = new Personnel
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                GovernmentId = NormalizeString(request.GovernmentId),
                PassportNo = NormalizeString(request.PassportNo),
                Gender = request.Gender,
                BirthDay = request.BirthDay?.Date,
                DialCode = NormalizeString(request.DialCode),
                Telephone = NormalizeString(request.Telephone),
                Mail = NormalizeString(request.Mail),
                Title = NormalizeString(request.Title),
                RoleId = request.RoleId,
                CreatedDate = DateTime.UtcNow
            };

            await _personnelRepository.AddAsync(personnel);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(personnel, role.Name);
        }

        public async Task<PersonnelDto?> UpdateAsync(
            Guid id,
            UpdatePersonnelDto request)
        {
            var personnel = await _personnelRepository
                .GetByIdAsync(id);

            if (personnel == null)
                return null;

            ValidatePersonnel(
                request.FirstName,
                request.LastName,
                request.Gender,
                request.BirthDay,
                request.RoleId);

            var role = await GetRoleAsync(request.RoleId);

            personnel.FirstName = request.FirstName.Trim();
            personnel.LastName = request.LastName.Trim();
            personnel.GovernmentId = NormalizeString(request.GovernmentId);
            personnel.PassportNo = NormalizeString(request.PassportNo);
            personnel.Gender = request.Gender;
            personnel.BirthDay = request.BirthDay?.Date;
            personnel.DialCode = NormalizeString(request.DialCode);
            personnel.Telephone = NormalizeString(request.Telephone);
            personnel.Mail = NormalizeString(request.Mail);
            personnel.Title = NormalizeString(request.Title);
            personnel.RoleId = request.RoleId;

            _personnelRepository.Update(personnel);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(personnel, role.Name);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var personnel = await _personnelRepository
                .GetByIdAsync(id);

            if (personnel == null)
                return false;

            var hasTransport = await _transportRepository
                .AnyAsync(x => x.AssignedUserId == id);

            if (hasTransport)
            {
                throw new ConflictException(
                    "The personnel cannot be deleted because " +
                    "they are assigned to transport records.");
            }

            _personnelRepository.Delete(personnel);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<Role> GetRoleAsync(Guid roleId)
        {
            var role = await _roleRepository
                .GetByIdAsync(roleId);

            if (role == null)
            {
                throw new NotFoundException(
                    "Role not found.");
            }

            return role;
        }

        private static void ValidatePersonnel(
            string? firstName,
            string? lastName,
            Gender? gender,
            DateTime? birthDay,
            Guid roleId)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                errors.Add("First name is required.");
            }
            else if (firstName.Trim().Length > 100)
            {
                errors.Add(
                    "First name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                errors.Add("Last name is required.");
            }
            else if (lastName.Trim().Length > 100)
            {
                errors.Add(
                    "Last name cannot exceed 100 characters.");
            }

            if (roleId == Guid.Empty)
            {
                errors.Add("Role is required.");
            }

            if (gender.HasValue &&
                !Enum.IsDefined(typeof(Gender), gender.Value))
            {
                errors.Add("Invalid gender value.");
            }

            if (birthDay.HasValue &&
                birthDay.Value.Date > DateTime.UtcNow.Date)
            {
                errors.Add(
                    "Birth date cannot be in the future.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        private static string? NormalizeString(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static PersonnelDto MapToDto(
            Personnel personnel,
            string roleName)
        {
            return new PersonnelDto
            {
                Id = personnel.Id,
                FirstName = personnel.FirstName,
                LastName = personnel.LastName,
                GovernmentId = personnel.GovernmentId,
                PassportNo = personnel.PassportNo,
                Gender = personnel.Gender,
                BirthDay = personnel.BirthDay,
                DialCode = personnel.DialCode,
                Telephone = personnel.Telephone,
                Mail = personnel.Mail,
                Title = personnel.Title,
                RoleId = personnel.RoleId,
                RoleName = roleName,
                CreatedDate = personnel.CreatedDate,
                CreatedBy = personnel.CreatedBy,
                UpdatedDate = personnel.UpdatedDate,
                UpdatedBy = personnel.UpdatedBy
            };
        }
    }
}