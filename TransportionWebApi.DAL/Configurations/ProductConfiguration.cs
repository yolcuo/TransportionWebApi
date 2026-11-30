using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class ProductConfiguration
        : BaseEntityConfiguration<Product>
    {
        public override void Configure(
            EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);

            builder.ToTable("Products");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.CanBeSold)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.CanBeRented)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.SalePrice)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.RentalPrice)
                .HasPrecision(18, 2)
                .IsRequired(false);

            builder.Property(x => x.RentalPriceType)
                .HasConversion<int>()
                .IsRequired(false);

            // Indexes
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.Name);
        }
    }
}