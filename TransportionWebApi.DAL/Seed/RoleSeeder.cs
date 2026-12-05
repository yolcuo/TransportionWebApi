using Microsoft.EntityFrameworkCore;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Seed
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(
            TransportionDbContext context,
            CancellationToken cancellationToken = default)
        {
            var definitions = new[]
            {
                new
                {
                    Name = "Admin",
                    Code = RoleCodes.Admin,
                    Description = "System administrator."
                },
                new
                {
                    Name = "Manager",
                    Code = RoleCodes.Manager,
                    Description = "CRM manager."
                },
                new
                {
                    Name = "Personnel",
                    Code = RoleCodes.Personnel,
                    Description = "CRM personnel."
                }
            };

            foreach (var definition in definitions)
            {
                var existingRole = await context.Roles
                    .IgnoreQueryFilters()
                    .SingleOrDefaultAsync(
                        x => x.Code == definition.Code,
                        cancellationToken);

                if (existingRole != null)
                {
                    if (!existingRole.IsSystemRole ||
                        existingRole.IsDeleted ||
                        !existingRole.IsActive)
                    {
                        throw new InvalidOperationException(
                            $"Invalid system role: {definition.Code}");
                    }

                    continue;
                }

                var nameExists = await context.Roles
                    .AnyAsync(
                        x => x.Name == definition.Name,
                        cancellationToken);

                if (nameExists)
                {
                    throw new InvalidOperationException(
                        $"Role name conflict: {definition.Name}");
                }

                var role = new Role
                {
                    Id = Guid.NewGuid(),

                    Name = definition.Name,
                    Code = definition.Code,
                    Description = definition.Description,

                    IsActive = true,
                    IsSystemRole = true,
                    IsDeleted = false,

                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = Guid.Empty
                };

                await context.Roles.AddAsync(
                    role,
                    cancellationToken);
            }

            await context.SaveChangesAsync(
                cancellationToken);
        }
    }
}