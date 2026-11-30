using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportCartItemConfiguration
        : BaseEntityConfiguration<TransportCartItem>
    {
        public override void Configure(
            EntityTypeBuilder<TransportCartItem> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportCartItems");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.ItemType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ProductId)
                .IsRequired(false);

            builder.Property(x => x.ServiceId)
                .IsRequired(false);

            builder.Property(x => x.TransactionType)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Quantity)
                .HasPrecision(18, 6)
                .IsRequired()
                .HasDefaultValue(1m);

            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.RentalStartDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.RentalEndDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.RentalPriceType)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.ServicePricingType)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.ItemNote)
                .HasMaxLength(1000);

            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.CartItems)
                .HasForeignKey(x => x.TransportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Service)
                .WithMany()
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TransportId);

            builder.HasIndex(x => x.ProductId);

            builder.HasIndex(x => x.ServiceId);

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.ItemType
            });
        }
    }
}