using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CustomerAddressConfiguration
        : BaseEntityConfiguration<CustomerAddress>
    {
        public override void Configure(
            EntityTypeBuilder<CustomerAddress> builder)
        {
            base.Configure(builder);

            builder.ToTable("CustomerAddresses");

            builder.Property(x => x.CustomerId)
                .IsRequired();

            builder.Property(x => x.AddressTitle)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.AddressType)
                .HasConversion<int>()
                .IsRequired();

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

            builder.Property(x => x.FloorNumber)
                .IsRequired(false);

            builder.Property(x => x.AddressDetail)
                .HasMaxLength(500);

            builder.Property(x => x.IsDefault)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.IsBillingAddress)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(x => x.Customer)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.CustomerId)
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
            builder.HasIndex(x => x.CustomerId);

            builder.HasIndex(x => new
            {
                x.CustomerId,
                x.IsDefault
            })
            .IsUnique()
            .HasFilter("[IsDefault] = 1 AND [IsDeleted] = 0");
        }
    }
}