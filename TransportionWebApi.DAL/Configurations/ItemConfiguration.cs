using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class ItemConfiguration
        : BaseEntityConfiguration<Item>
    {
        public override void Configure(
            EntityTypeBuilder<Item> builder)
        {
            base.Configure(builder);

            builder.ToTable("Items");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.CategoryId)
                .IsRequired();

            builder.Property(x => x.DefaultWidth)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DefaultHeight)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DefaultDepth)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DefaultVolume)
                .HasPrecision(18, 6)
                .IsRequired();

            builder.Property(x => x.DefaultWeight)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DefaultPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.CanBeAssembled)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.CanBeDisassembled)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.DefaultAssemblyPrice)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            builder.Property(x => x.DefaultDisassemblyPrice)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            // Relationships
            builder.HasOne(x => x.Category)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.Name);

            builder.HasIndex(x => x.CategoryId);
        }
    }
}