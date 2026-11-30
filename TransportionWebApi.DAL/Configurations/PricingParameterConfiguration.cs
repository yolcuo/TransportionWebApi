using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class PricingParameterConfiguration
        : BaseEntityConfiguration<PricingParameter>
    {
        public override void Configure(
            EntityTypeBuilder<PricingParameter> builder)
        {
            base.Configure(builder);

            builder.ToTable("PricingParameters");

            builder.Property(x => x.TransportType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.TransportScope)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.BaseAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.PricePerKm)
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
            builder.HasIndex(x => new
            {
                x.TransportType,
                x.TransportScope,
                x.ValidFrom
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.TransportType,
                x.TransportScope,
                x.IsActive,
                x.ValidFrom,
                x.ValidUntil
            });
        }
    }
}