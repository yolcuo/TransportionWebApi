using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class RolePermissionConfiguration
        : BaseEntityConfiguration<RolePermission>
    {
        public override void Configure(
            EntityTypeBuilder<RolePermission> builder)
        {
            base.Configure(builder);

            builder.ToTable("RolePermissions");

            builder.Property(x => x.RoleId)
                .IsRequired();

            builder.Property(x => x.PermissionId)
                .IsRequired();

            // Relationships

            builder.HasOne(x => x.Role)
                .WithMany(x => x.RolePermissions)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Permission)
                .WithMany(x => x.RolePermissions)
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => new
            {
                x.RoleId,
                x.PermissionId
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.PermissionId);
        }
    }
}