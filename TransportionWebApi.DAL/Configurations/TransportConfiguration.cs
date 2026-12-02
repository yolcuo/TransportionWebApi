using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportConfiguration
        : BaseEntityConfiguration<Transport>
    {
        public override void Configure(
            EntityTypeBuilder<Transport> builder)
        {
            base.Configure(builder);

            builder.ToTable("Transports");

            builder.Property(x => x.CustomerId)
                .IsRequired();

            builder.Property(x => x.TransportNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.TransportType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.TransportScope)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.InternalNote)
                .HasMaxLength(2000);

            builder.Property(x => x.SourceChannel)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.EstimatedTotalVolume)
                .HasPrecision(18, 6)
                .HasDefaultValue(0m);

            builder.Property(x => x.EstimatedTotalWeight)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            builder.Property(x => x.AssignedUserId)
                .IsRequired(false);

            builder.Property(x => x.TargetPickupDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.TargetDeliveryDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.ActualPickupDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.ActualDeliveryDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.CalculatedAmount)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.OfferedAmount)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.CancelledReason)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.CancelledReasonDetail)
                .HasMaxLength(1000);

            builder.Property(x => x.CompanyPickupDistanceKm)
    .HasPrecision(18, 4)
    .IsRequired(false);

            builder.Property(x => x.PickupDeliveryDistanceKm)
                .HasPrecision(18, 4)
                .IsRequired(false);

            // Relationships
            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AssignedUser)
                .WithMany()
                .HasForeignKey(x => x.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TransportNumber)
                .IsUnique();

            builder.HasIndex(x => x.CustomerId);

            builder.HasIndex(x => x.AssignedUserId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => x.CreatedDate);

            builder.HasIndex(x => x.TargetPickupDate);

            builder.HasIndex(x => x.TargetDeliveryDate);

            builder.HasIndex(x => new
            {
                x.Status,
                x.TargetPickupDate
            });
        }
    }
}