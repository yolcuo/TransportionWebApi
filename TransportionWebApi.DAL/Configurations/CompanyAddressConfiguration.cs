using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CompanyAddressConfiguration
        : BaseEntityConfiguration<CompanyAddress>
    {
        public override void Configure(
            EntityTypeBuilder<CompanyAddress> builder)
        {
            base.Configure(builder);

            builder.ToTable("CompanyAddresses");

            builder.Property(x => x.CompanyId)
                .IsRequired();

            builder.Property(x => x.AddressTitle)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CountryId)
                .IsRequired();

            builder.Property(x => x.CityId)
                .IsRequired();

            builder.Property(x => x.PostalCodeId)
                .IsRequired();

            builder.Property(x => x.Street)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.HouseNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.AddressDetail)
                .HasMaxLength(500);

            builder.Property(x => x.Latitude)
                .HasPrecision(10, 7)
                .IsRequired(false);

            builder.Property(x => x.Longitude)
                .HasPrecision(10, 7)
                .IsRequired(false);

            // Relationships
            builder.HasOne(x => x.Company)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Country)
                .WithMany()
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PostalCode)
                .WithMany()
                .HasForeignKey(x => x.PostalCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.CompanyId);
        }
    }
}