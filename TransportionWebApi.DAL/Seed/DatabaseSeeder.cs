using System.Data;
using Microsoft.EntityFrameworkCore;
using TransportionWebApi.DAL.Context;

namespace TransportionWebApi.DAL.Seed
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(
            TransportionDbContext context,
            CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            try
            {
                await AcquireSeedLockAsync(
                    context,
                    cancellationToken);

                await RoleSeeder.SeedAsync(
                    context,
                    cancellationToken);

                await PermissionSeeder.SeedAsync(
                    context,
                    cancellationToken);

                await RolePermissionSeeder.SeedAsync(
                    context,
                    cancellationToken);

                await transaction.CommitAsync(
                    cancellationToken);
            }
            catch
            {
                context.ChangeTracker.Clear();

                throw;
            }
        }

        private static async Task AcquireSeedLockAsync(
            TransportionDbContext context,
            CancellationToken cancellationToken)
        {
            await context.Database.ExecuteSqlRawAsync(
                @"
                DECLARE @Result INT;

                EXEC @Result = sp_getapplock
                    @Resource = N'TransportionWebApi.DatabaseSeeder',
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction',
                    @LockTimeout = 30000;

                IF @Result < 0
                BEGIN
                    THROW 50001,
                        'Could not acquire database seed lock.',
                        1;
                END;
                ",
                cancellationToken);
        }
    }
}