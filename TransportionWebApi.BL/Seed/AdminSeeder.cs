using Microsoft.Extensions.Options;
using System.Data;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.BL.Seed
{
    public class AdminSeeder
    {
        private readonly IGenericRepository<Personnel> _personnel;
        private readonly IGenericRepository<Role> _role;
        private readonly IGenericRepository<PersonnelRole> _personnelRole;

        private readonly IPasswordService _passwordService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly AdminSeedOptions _options;

        public AdminSeeder(
            IGenericRepository<Personnel> personnel,
            IGenericRepository<Role> role,
            IGenericRepository<PersonnelRole> personnelRole,
            IPasswordService passwordService,
            IUnitOfWork unitOfWork,
            IOptions<AdminSeedOptions> options)
        {
            _personnel = personnel;
            _role = role;
            _personnelRole = personnelRole;

            _passwordService = passwordService;
            _unitOfWork = unitOfWork;

            _options = options.Value;
        }

        public async Task SeedAsync()
        {
            if (!_options.Enabled)
                return;

            await _unitOfWork.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var adminRole = await _role.GetAsync(x =>
                    x.Code == RoleCodes.Admin &&
                    x.IsActive &&
                    x.IsSystemRole);

                if (adminRole == null)
                {
                    throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Role);
                }

                var adminRelations =
                    await _personnelRole.GetAllAsync(x =>
                        x.RoleId == adminRole.Id);

                var adminPersonnelIds = adminRelations
                    .Select(x => x.PersonnelId)
                    .Distinct()
                    .ToList();

                var adminExists =
                    adminPersonnelIds.Count > 0 &&
                    await _personnel.AnyAsync(x =>
                        adminPersonnelIds.Contains(x.Id) &&
                        x.IsActive &&
                        x.Username != null &&
                        x.Username != "" &&
                        x.PasswordHash != null &&
                        x.PasswordHash != "");

                if (adminExists)
                {
                    await _unitOfWork.CommitTransactionAsync();

                    return;
                }

                ValidateOptions();

                var username = _options.Username.Trim();

                var usernameExists =
                    await _personnel.AnyAsync(x =>
                        x.Username == username);

                if (usernameExists)
                {
                    throw new InvalidOperationException(
                        "The administrator seed username already exists.");
                }

                var now = DateTime.UtcNow;

                var admin = new Personnel
                {
                    Id = Guid.NewGuid(),

                    FirstName = _options.FirstName.Trim(),
                    LastName = _options.LastName.Trim(),

                    Username = username,

                    PasswordHash =
                        _passwordService.HashPassword(
                            _options.Password),

                    IsActive = true,

                    FailedLoginCount = 0,
                    LockoutEndDate = null,
                    LastLoginDate = null,

                    MustChangePassword = true,
                    PasswordChangedDate = now,

                    CreatedDate = now,
                    CreatedBy = Guid.Empty,

                    IsDeleted = false
                };

                await _personnel.AddAsync(admin);

                var personnelRole = new PersonnelRole
                {
                    Id = Guid.NewGuid(),

                    PersonnelId = admin.Id,
                    RoleId = adminRole.Id,

                    CreatedDate = now,
                    CreatedBy = Guid.Empty,

                    IsDeleted = false
                };

                await _personnelRole.AddAsync(
                    personnelRole);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }

        private void ValidateOptions()
        {
            if (string.IsNullOrWhiteSpace(_options.FirstName) ||
                _options.FirstName.Trim().Length > 100)
            {
                throw new InvalidOperationException(
                    "AdminSeed FirstName is invalid.");
            }

            if (string.IsNullOrWhiteSpace(_options.LastName) ||
                _options.LastName.Trim().Length > 100)
            {
                throw new InvalidOperationException(
                    "AdminSeed LastName is invalid.");
            }

            if (string.IsNullOrWhiteSpace(_options.Username))
            {
                throw new InvalidOperationException(
                    "AdminSeed Username is required.");
            }

            var username = _options.Username.Trim();

            if (username.Length > 100 ||
                username.Any(char.IsWhiteSpace))
            {
                throw new InvalidOperationException(
                    "AdminSeed Username is invalid.");
            }

            _passwordService.ValidatePassword(
                _options.Password);
        }
    }
}