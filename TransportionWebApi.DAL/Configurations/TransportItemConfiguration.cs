using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportItemConfiguration
        : BaseEntityConfiguration<TransportItem>
    {
        public override void Configure(
            EntityTypeBuilder<TransportItem> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportItems");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.ItemId)
                .IsRequired();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.Width)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Height)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Depth)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Volume)
                .HasPrecision(18, 6)
                .IsRequired();

            builder.Property(x => x.Weight)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.CalculatedAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.RequiresAssembly)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.RequiresDisassembly)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.AssemblyAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            builder.Property(x => x.DisassemblyAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.TransportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Item)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TransportId);

            builder.HasIndex(x => x.ItemId);

            builder.HasIndex(x => new
            {
                x.TransportId,
                x.ItemId
            });
        }
    }
}