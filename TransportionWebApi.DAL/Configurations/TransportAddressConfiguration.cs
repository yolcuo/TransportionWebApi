using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportAddressConfiguration
        : BaseEntityConfiguration<TransportAddress>
    {
        public override void Configure(
            EntityTypeBuilder<TransportAddress> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportAddresses");

            builder.Property(x => x.TransportId)
                .IsRequired();

            builder.Property(x => x.AddressRole)
                .HasConversion<int>()
                .IsRequired();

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

            builder.Property(x => x.AddressDetail)
                .HasMaxLength(500);

            builder.Property(x => x.FloorNumber)
                .IsRequired(false);

            builder.Property(x => x.HasElevator)
                .IsRequired(false);

            builder.Property(x => x.IsElevatorSuitable)
                .IsRequired(false);

            builder.Property(x => x.RequiresExternalLift)
                .IsRequired(false);

            builder.Property(x => x.WalkingDistance)
                .HasPrecision(18, 4)
                .IsRequired(false);

            builder.Property(x => x.RequiresParkingPermit)
                .IsRequired(false);

            builder.Property(x => x.Latitude)
                .HasPrecision(10, 7)
                .IsRequired(false);

            builder.Property(x => x.Longitude)
                .HasPrecision(10, 7)
                .IsRequired(false);

            builder.Property(x => x.HasParkingArea)
                .IsRequired(false);

            builder.Property(x => x.RequiresStreetClosure)
                .IsRequired(false);

            builder.Property(x => x.StreetClosurePermitBy)
                .HasConversion<int>()
                .IsRequired(false);

            // Relationships
            builder.HasOne(x => x.Transport)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.TransportId)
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
            builder.HasIndex(x => new
            {
                x.TransportId,
                x.AddressRole
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        }
    }
}