using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CityConfiguration
        : BaseEntityConfiguration<City>
    {
        public override void Configure(EntityTypeBuilder<City> builder)
        {
            base.Configure(builder);

            builder.ToTable("Cities");

            builder.Property(x => x.CityName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.CountryId)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.CountryId,
                x.CityName
            });

            // Relationships
            builder.HasOne(x => x.Country)
                .WithMany(x => x.Cities)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}