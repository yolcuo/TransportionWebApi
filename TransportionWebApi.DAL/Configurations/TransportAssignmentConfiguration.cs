using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportAssignmentConfiguration
        : BaseEntityConfiguration<TransportAssignment>
    {
        public override void Configure(
            EntityTypeBuilder<TransportAssignment> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportAssignments");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.CompanyId)
                .IsRequired();

            builder.Property(x => x.CompanyAddressId)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.AssignedDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.ResponseDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.UnassignedDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.IsCurrent)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.ChangeReason)
                .HasMaxLength(1000);

            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.Assignments)
                .HasForeignKey(x => x.TransportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CompanyAddress)
                .WithMany()
                .HasForeignKey(x => x.CompanyAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TransportId);

            builder.HasIndex(x => x.CompanyId);

            builder.HasIndex(x => x.CompanyAddressId);

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.IsCurrent
            })
            .IsUnique()
            .HasFilter("[IsCurrent] = 1 AND [IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.CompanyId,
                x.Status
            });

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.AssignedDate
            });
        }
    }
}