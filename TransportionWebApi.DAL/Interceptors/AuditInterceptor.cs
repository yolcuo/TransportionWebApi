using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Interceptors
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
         private readonly IServiceProvider _serviceProvider;

        public AuditInterceptor(
            IServiceProvider serviceProvider)
        {
           
            _serviceProvider = serviceProvider;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            ApplyAudit(eventData.Context);

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>>
            SavingChangesAsync(
                DbContextEventData eventData,
                InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
        {
            ApplyAudit(eventData.Context);

            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

        private void ApplyAudit(DbContext? context)
        {
            if (context == null)
                return;

            var now = DateTime.UtcNow;

            var personnelId = _serviceProvider
     .GetRequiredService<ICurrentUserService>()
     .PersonnelId;

            foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = now;

                    if (personnelId.HasValue)
                    {
                        entry.Entity.CreatedBy =
                            personnelId.Value;
                    }

                    entry.Entity.UpdatedDate = null;
                    entry.Entity.UpdatedBy = null;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(x => x.CreatedDate)
                        .IsModified = false;

                    entry.Property(x => x.CreatedBy)
                        .IsModified = false;

                    entry.Entity.UpdatedDate = now;

                    if (personnelId.HasValue)
                    {
                        entry.Entity.UpdatedBy =
                            personnelId.Value;
                    }
                    else
                    {
                        entry.Entity.UpdatedBy = null;
                    }
                }
            }
        }
    }
}