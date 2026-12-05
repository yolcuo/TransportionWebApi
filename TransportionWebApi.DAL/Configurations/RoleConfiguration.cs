using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class RoleConfiguration
        : BaseEntityConfiguration<Role>
    {
        public override void Configure(
            EntityTypeBuilder<Role> builder)
        {
            base.Configure(builder);

            builder.ToTable("Roles");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50)
                .UseCollation("Latin1_General_100_CI_AS");

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.IsSystemRole)
                .IsRequired()
                .HasDefaultValue(false);

            // Indexes

            builder.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.Code)
                .IsUnique();
        }
    }
}