using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class PostalCodeConfiguration
        : BaseEntityConfiguration<PostalCode>
    {
        public override void Configure(EntityTypeBuilder<PostalCode> builder)
        {
            base.Configure(builder);

            builder.ToTable("PostalCodes");

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.CityId)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.CityId,
                x.Code
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.Code);

            // Relationships
            builder.HasOne(x => x.City)
                .WithMany(x => x.PostalCodes)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}