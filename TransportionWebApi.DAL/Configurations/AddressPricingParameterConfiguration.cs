using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class AddressPricingParameterConfiguration
        : BaseEntityConfiguration<AddressPricingParameter>
    {
        public override void Configure(
            EntityTypeBuilder<AddressPricingParameter> builder)
        {
            base.Configure(builder);

            builder.ToTable("AddressPricingParameters");

            builder.Property(x => x.FloorPricePerFloor)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.WalkingPricePerMeter)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.NoParkingAreaFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ParkingPermitFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ExternalLiftFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.StreetClosureFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.StreetClosurePermitFee)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ValidFrom)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.ValidUntil)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(x => x.ValidFrom)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.IsActive,
                x.ValidFrom,
                x.ValidUntil
            });
        }
    }
}