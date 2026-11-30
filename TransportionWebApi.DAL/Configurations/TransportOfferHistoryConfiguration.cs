using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportOfferHistoryConfiguration
        : BaseEntityConfiguration<TransportOfferHistory>
    {
        public override void Configure(
            EntityTypeBuilder<TransportOfferHistory> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportOfferHistories");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.PriceCalculationId)
                .IsRequired();

            builder.Property(x => x.CalculatedAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.OfferedAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.PreviousOfferedAmount)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.ChangeReason)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.ChangeReasonDetail)
                .HasMaxLength(1000);

            builder.Property(x => x.OfferStatus)
                .HasConversion<int>()
                .IsRequired();

            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.OfferHistories)
                .HasForeignKey(x => x.TransportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PriceCalculation)
                .WithMany()
                .HasForeignKey(x => x.PriceCalculationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TransportId);

            builder.HasIndex(x => x.PriceCalculationId);

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.CreatedDate
            });

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.OfferStatus
            });
        }
    }
}