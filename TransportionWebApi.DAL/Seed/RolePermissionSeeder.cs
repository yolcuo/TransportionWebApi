using Microsoft.EntityFrameworkCore;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Seed
{
    public static class RolePermissionSeeder
    {
        public static async Task SeedAsync(
            TransportionDbContext context,
            CancellationToken cancellationToken = default)
        {
            var roles = await context.Roles
                .Where(x =>
                    x.IsSystemRole &&
                    x.IsActive)
                .ToListAsync(cancellationToken);

            var admin = roles.Single(x =>
                x.Code == RoleCodes.Admin);

            var manager = roles.Single(x =>
                x.Code == RoleCodes.Manager);

            var personnel = roles.Single(x =>
                x.Code == RoleCodes.Personnel);

            var permissions = await context.Permissions
                .Where(x => x.IsActive)
                .ToListAsync(cancellationToken);

            var definedCodes = PermissionSeeder
                .GetPermissionCodes()
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var permissionByCode = permissions
                .Where(x => definedCodes.Contains(x.Code))
                .ToDictionary(
                    x => x.Code,
                    StringComparer.OrdinalIgnoreCase);

            // Admin always receives all defined permissions.

            await AddMissingPermissionsAsync(
                context,
                admin.Id,
                definedCodes,
                permissionByCode,
                cancellationToken);

            // Default Manager and Personnel permissions
            // must be initialized only once.

            var defaultPermissionsSeeded =
                await context.SeedHistories
                    .IgnoreQueryFilters()
                    .AnyAsync(x =>
                        x.Code ==
                            SeedCodes.DefaultRolePermissionsV1,
                        cancellationToken);

            if (!defaultPermissionsSeeded)
            {
                await AddMissingPermissionsAsync(
                    context,
                    manager.Id,
                    GetManagerPermissions(),
                    permissionByCode,
                    cancellationToken);

                await AddMissingPermissionsAsync(
                    context,
                    personnel.Id,
                    GetPersonnelPermissions(),
                    permissionByCode,
                    cancellationToken);

                await context.SeedHistories.AddAsync(
                    new SeedHistory
                    {
                        Id = Guid.NewGuid(),

                        Code =
                            SeedCodes.DefaultRolePermissionsV1,

                        Description =
                            "Initial Manager and Personnel permissions.",

                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = Guid.Empty,

                        IsDeleted = false
                    },
                    cancellationToken);
            }

            await context.SaveChangesAsync(
                cancellationToken);
            await SeedManagerPersonnelPermissionsAsync(
    context,
    cancellationToken);
        }

        private static async Task AddMissingPermissionsAsync(
            TransportionDbContext context,
            Guid roleId,
            IEnumerable<string> permissionCodes,
            Dictionary<string, Permission> permissionByCode,
            CancellationToken cancellationToken)
        {
            var existingPermissionIds =
                await context.RolePermissions
                    .Where(x => x.RoleId == roleId)
                    .Select(x => x.PermissionId)
                    .ToListAsync(cancellationToken);

            var existingIds =
                existingPermissionIds.ToHashSet();

            var newRelations = new List<RolePermission>();

            foreach (var code in permissionCodes
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!permissionByCode.TryGetValue(
                    code,
                    out var permission))
                {
                    throw new InvalidOperationException(
                        $"Permission not found: {code}");
                }

                if (!existingIds.Add(permission.Id))
                    continue;

                newRelations.Add(
                    new RolePermission
                    {
                        Id = Guid.NewGuid(),

                        RoleId = roleId,
                        PermissionId = permission.Id,

                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = Guid.Empty,

                        IsDeleted = false
                    });
            }

            if (newRelations.Count > 0)
            {
                await context.RolePermissions.AddRangeAsync(
                    newRelations,
                    cancellationToken);
            }
        }

        private static HashSet<string>
            GetPersonnelPermissions()
        {
            return new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                // Location

                PermissionCodes.CountryView,
                PermissionCodes.CityView,
                PermissionCodes.PostalCodeView,

                // Customer

                PermissionCodes.CustomerView,
                PermissionCodes.CustomerCreate,
                PermissionCodes.CustomerUpdate,

                // Customer Address

                PermissionCodes.CustomerAddressView,
                PermissionCodes.CustomerAddressCreate,
                PermissionCodes.CustomerAddressUpdate,
                PermissionCodes.CustomerAddressDelete,

                // Company

                PermissionCodes.CompanyView,
                PermissionCodes.CompanyAddressView,

                // Catalog

                PermissionCodes.ItemCategoryView,
                PermissionCodes.ItemView,
                PermissionCodes.ProductView,
                PermissionCodes.ServiceView,

                // Transport

                PermissionCodes.TransportView,
                PermissionCodes.TransportCreate,
                PermissionCodes.TransportUpdate,
                PermissionCodes.TransportManageDistances,

                // Transport Address

                PermissionCodes.TransportAddressView,
                PermissionCodes.TransportAddressCreate,
                PermissionCodes.TransportAddressUpdate,
                PermissionCodes.TransportAddressDelete,

                // Transport Item

                PermissionCodes.TransportItemView,
                PermissionCodes.TransportItemCreate,
                PermissionCodes.TransportItemUpdate,
                PermissionCodes.TransportItemDelete,

                // Transport Assignment

                PermissionCodes.TransportAssignmentView,
                PermissionCodes.TransportAssignmentCreate,

                // Transport Cart

                PermissionCodes.TransportCartItemView,
                PermissionCodes.TransportCartItemCreate,
                PermissionCodes.TransportCartItemUpdate,
                PermissionCodes.TransportCartItemDelete,

                // Price Calculation

                PermissionCodes.PriceCalculationView,
                PermissionCodes.PriceCalculationCalculate,

                // Transport Offer

                PermissionCodes.TransportOfferView,
                PermissionCodes.TransportOfferCreate,
                PermissionCodes.TransportOfferSend
            };
        }

        private static HashSet<string>
            GetManagerPermissions()
        {
            var permissions = GetPersonnelPermissions();

            permissions.UnionWith(
                new[]
                {
                    // Personnel

                    PermissionCodes.PersonnelView,

                    // Customer

                    PermissionCodes.CustomerDelete,

                    // Company

                    PermissionCodes.CompanyCreate,
                    PermissionCodes.CompanyUpdate,
                    PermissionCodes.CompanyDelete,

                    // Company Address

                    PermissionCodes.CompanyAddressCreate,
                    PermissionCodes.CompanyAddressUpdate,
                    PermissionCodes.CompanyAddressDelete,

                    // Item Category

                    PermissionCodes.ItemCategoryCreate,
                    PermissionCodes.ItemCategoryUpdate,
                    PermissionCodes.ItemCategoryDelete,

                    // Item

                    PermissionCodes.ItemCreate,
                    PermissionCodes.ItemUpdate,
                    PermissionCodes.ItemDelete,

                    // Product

                    PermissionCodes.ProductCreate,
                    PermissionCodes.ProductUpdate,
                    PermissionCodes.ProductDelete,

                    // Service

                    PermissionCodes.ServiceCreate,
                    PermissionCodes.ServiceUpdate,
                    PermissionCodes.ServiceDelete,

                    // Pricing Parameter

                    PermissionCodes.PricingParameterView,
                    PermissionCodes.PricingParameterCreate,
                    PermissionCodes.PricingParameterUpdate,
                    PermissionCodes.PricingParameterDelete,

                    // Address Pricing Parameter

                    PermissionCodes.AddressPricingParameterView,
                    PermissionCodes.AddressPricingParameterCreate,
                    PermissionCodes.AddressPricingParameterUpdate,
                    PermissionCodes.AddressPricingParameterDelete,

                    // Transport

                    PermissionCodes.TransportDelete,
                    PermissionCodes.TransportCancel,
                    PermissionCodes.TransportManageStatus,
                    PermissionCodes.TransportManageActualDates,

                    // Transport Assignment

                    PermissionCodes.TransportAssignmentManageStatus,

                    // Transport Offer

                    PermissionCodes.TransportOfferApprove,
                    PermissionCodes.TransportOfferReject
                });

            return permissions;
        }
        private static async Task SeedManagerPersonnelPermissionsAsync(
    TransportionDbContext context,
    CancellationToken cancellationToken)
        {
            var alreadySeeded = await context.SeedHistories
                .IgnoreQueryFilters()
                .AnyAsync(x =>
                    x.Code == SeedCodes.ManagerPersonnelPermissionsV2,
                    cancellationToken);

            if (alreadySeeded)
                return;

            var managerRole = await context.Roles
                .SingleOrDefaultAsync(x =>
                    x.Code == RoleCodes.Manager &&
                    x.IsActive &&
                    x.IsSystemRole,
                    cancellationToken);

            if (managerRole == null)
            {
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Role);
            }

            var permissionCodes = new[]
            {
        PermissionCodes.PersonnelCreate,
        PermissionCodes.PersonnelManageAccount,
        PermissionCodes.PersonnelResetPassword
    };

            var permissions = await context.Permissions
                .Where(x =>
                    permissionCodes.Contains(x.Code) &&
                    x.IsActive)
                .ToListAsync(cancellationToken);

            if (permissions.Count != permissionCodes.Length)
            {
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Role);
            }

            var existingPermissionIds = await context.RolePermissions
                .Where(x => x.RoleId == managerRole.Id)
                .Select(x => x.PermissionId)
                .ToListAsync(cancellationToken);

            foreach (var permission in permissions)
            {
                if (existingPermissionIds.Contains(permission.Id))
                    continue;

                context.RolePermissions.Add(new RolePermission
                {
                    Id = Guid.NewGuid(),
                    RoleId = managerRole.Id,
                    PermissionId = permission.Id,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = Guid.Empty,
                    IsDeleted = false
                });
            }

            context.SeedHistories.Add(new SeedHistory
            {
                Id = Guid.NewGuid(),
                Code = SeedCodes.ManagerPersonnelPermissionsV2,
                Description = "Manager personnel management permissions.",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                IsDeleted = false
            });

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}