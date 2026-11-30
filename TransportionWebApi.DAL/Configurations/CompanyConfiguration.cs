using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CompanyConfiguration
        : BaseEntityConfiguration<Company>
    {
        public override void Configure(EntityTypeBuilder<Company> builder)
        {
            base.Configure(builder);

            builder.ToTable("Companies");

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.TaxNo)
                .HasMaxLength(50);

            builder.Property(x => x.TaxOffice)
                .HasMaxLength(150);

            builder.Property(x => x.Telephone)
                .HasMaxLength(30);

            builder.Property(x => x.Email)
                .HasMaxLength(254);

            // Indexes
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(x => x.Name);

            builder.HasIndex(x => x.TaxNo);
        }
    }
}