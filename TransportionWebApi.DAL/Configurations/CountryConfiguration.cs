using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CountryConfiguration
        : BaseEntityConfiguration<Country>
    {
        public override void Configure(EntityTypeBuilder<Country> builder)
        {
            base.Configure(builder);

            builder.ToTable("Countries");

            builder.Property(x => x.CountryName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CountryCode)
                .IsRequired()
                .HasMaxLength(2);

            builder.HasIndex(x => x.CountryCode)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        }
    }
}