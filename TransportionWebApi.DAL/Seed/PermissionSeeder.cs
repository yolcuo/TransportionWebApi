using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Seed
{
    public static class PermissionSeeder
    {
        private static readonly Dictionary<string, string> Modules =
            new(StringComparer.Ordinal)
            {
                { "PERSONNEL", "Personnel" },
                { "ROLE", "Role" },
                { "PERMISSION", "Permission" },

                { "COUNTRY", "Country" },
                { "CITY", "City" },
                { "POSTAL_CODE", "Postal Code" },

                { "CUSTOMER", "Customer" },
                { "CUSTOMER_ADDRESS", "Customer Address" },

                { "COMPANY", "Company" },
                { "COMPANY_ADDRESS", "Company Address" },

                { "ITEM_CATEGORY", "Item Category" },
                { "ITEM", "Item" },

                { "PRODUCT", "Product" },
                { "SERVICE", "Service" },

                { "PRICING_PARAMETER", "Pricing Parameter" },
                { "ADDRESS_PRICING_PARAMETER", "Address Pricing Parameter" },

                { "TRANSPORT", "Transport" },
                { "TRANSPORT_ADDRESS", "Transport Address" },
                { "TRANSPORT_ITEM", "Transport Item" },
                { "TRANSPORT_ASSIGNMENT", "Transport Assignment" },
                { "TRANSPORT_CART_ITEM", "Transport Cart Item" },

                { "PRICE_CALCULATION", "Price Calculation" },
                { "TRANSPORT_OFFER", "Transport Offer" },

                { "DASHBOARD", "Dashboard" }
            };

        public static async Task SeedAsync(
            TransportionDbContext context,
            CancellationToken cancellationToken = default)
        {
            var codes = GetPermissionCodes();

            var existingPermissions = await context.Permissions
                .IgnoreQueryFilters()
                .ToListAsync(cancellationToken);

            var existingByCode = existingPermissions
                .ToDictionary(
                    x => x.Code,
                    StringComparer.OrdinalIgnoreCase);

            var newPermissions = new List<Permission>();

            foreach (var code in codes)
            {
                var module = GetModule(code);

                if (existingByCode.TryGetValue(
                    code,
                    out var existingPermission))
                {
                    if (existingPermission.IsDeleted ||
                        !existingPermission.IsActive)
                    {
                        throw new InvalidOperationException(
                            $"Invalid permission: {code}");
                    }

                    continue;
                }

                var permission = new Permission
                {
                    Id = Guid.NewGuid(),

                    Name = GetPermissionName(code),
                    Code = code,
                    Module = module,

                    Description = null,

                    IsActive = true,
                    IsDeleted = false,

                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = Guid.Empty
                };

                newPermissions.Add(permission);
            }

            if (newPermissions.Count > 0)
            {
                await context.Permissions.AddRangeAsync(
                    newPermissions,
                    cancellationToken);

                await context.SaveChangesAsync(
                    cancellationToken);
            }
        }

        public static List<string> GetPermissionCodes()
        {
            var codes = typeof(PermissionCodes)
                .GetFields(
                    BindingFlags.Public |
                    BindingFlags.Static)
                .Where(x =>
                    x.IsLiteral &&
                    !x.IsInitOnly &&
                    x.FieldType == typeof(string))
                .Select(x =>
                    (string)x.GetRawConstantValue()!)
                .ToList();

            if (codes.Any(x =>
                string.IsNullOrWhiteSpace(x)))
            {
                throw new InvalidOperationException(
                    "Permission codes cannot be empty.");
            }

            if (codes.Count != codes
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count())
            {
                throw new InvalidOperationException(
                    "Duplicate permission codes detected.");
            }

            return codes
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToList();
        }

        private static string GetModule(string code)
        {
            var moduleKey = Modules.Keys
                .OrderByDescending(x => x.Length)
                .FirstOrDefault(x =>
                    code.StartsWith(
                        x + "_",
                        StringComparison.Ordinal));

            if (moduleKey == null)
            {
                throw new InvalidOperationException(
                    $"Permission module not found: {code}");
            }

            return Modules[moduleKey];
        }

        private static string GetPermissionName(
            string code)
        {
            var words = code
                .ToLowerInvariant()
                .Split(
                    '_',
                    StringSplitOptions.RemoveEmptyEntries);

            return string.Join(
                " ",
                words.Select(x =>
                    char.ToUpperInvariant(x[0]) +
                    x.Substring(1)));
        }
    }
}