using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class PersonnelRoleConfiguration
        : BaseEntityConfiguration<PersonnelRole>
    {
        public override void Configure(
            EntityTypeBuilder<PersonnelRole> builder)
        {
            base.Configure(builder);

            builder.ToTable("PersonnelRoles");

            builder.Property(x => x.PersonnelId)
                .IsRequired();

            builder.Property(x => x.RoleId)
                .IsRequired();

            // Relationships

            builder.HasOne(x => x.Personnel)
                .WithMany(x => x.PersonnelRoles)
                .HasForeignKey(x => x.PersonnelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Role)
                .WithMany(x => x.PersonnelRoles)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => new
            {
                x.PersonnelId,
                x.RoleId
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.RoleId);
        }
    }
}