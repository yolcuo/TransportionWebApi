using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class PriceCalculationConfiguration
        : BaseEntityConfiguration<PriceCalculation>
    {
        public override void Configure(
            EntityTypeBuilder<PriceCalculation> builder)
        {
            base.Configure(builder);

            builder.ToTable("PriceCalculations");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.CompanyId)
                .IsRequired();

            builder.Property(x => x.CompanyAddressId)
                .IsRequired();

            builder.Property(x => x.PricingParameterId)
                .IsRequired();

            builder.Property(x => x.AddressPricingParameterId)
                .IsRequired();

            builder.Property(x => x.CompanyPickupDistanceKm)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.PickupDeliveryDistanceKm)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.TotalDistanceKm)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.BaseAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.PricePerKm)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DistanceAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.PickupAddressAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DeliveryAddressAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TransportItemsAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.AssemblyAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DisassemblyAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ProductsAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ServicesAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.AdditionalFeesAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.CalculationVersion)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.IsCurrent)
                .IsRequired()
                .HasDefaultValue(true);
            builder.Property(x => x.InputSnapshotHash)
    .HasMaxLength(64)
    .IsUnicode(false)
    .IsRequired(false);
            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.PriceCalculations)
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

            builder.HasOne(x => x.PricingParameter)
                .WithMany()
                .HasForeignKey(x => x.PricingParameterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AddressPricingParameter)
                .WithMany()
                .HasForeignKey(x => x.AddressPricingParameterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => new
            {
                x.TransportId,
                x.CalculationVersion
            })
            .IsUnique();

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.IsCurrent
            })
            .IsUnique()
            .HasFilter("[IsCurrent] = 1 AND [IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.CreatedDate
            });
        }
    }
}