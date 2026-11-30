using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class ItemCategoryConfiguration
        : BaseEntityConfiguration<ItemCategory>
    {
        public override void Configure(
            EntityTypeBuilder<ItemCategory> builder)
        {
            base.Configure(builder);

            builder.ToTable("ItemCategories");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        }
    }
}