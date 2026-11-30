using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class CustomerConfiguration
        : BaseEntityConfiguration<Customer>
    {
        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            base.Configure(builder);

            builder.ToTable("Customers");

            builder.Property(x => x.FirstName)
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .HasMaxLength(100);

            builder.Property(x => x.GovernmentId)
                .HasMaxLength(50);

            builder.Property(x => x.PassportNo)
                .HasMaxLength(50);

            builder.Property(x => x.TaxNo)
                .HasMaxLength(50);

            builder.Property(x => x.Gender)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.BirthDay)
                .HasColumnType("date");

            builder.Property(x => x.CompanyName)
                .HasMaxLength(250);

            builder.Property(x => x.TaxOffice)
                .HasMaxLength(150);

            builder.Property(x => x.DialCode1)
                .HasMaxLength(10);

            builder.Property(x => x.Telephone1)
                .HasMaxLength(30);

            builder.Property(x => x.Mail1)
                .HasMaxLength(254);

            builder.Property(x => x.DialCode2)
                .HasMaxLength(10);

            builder.Property(x => x.Telephone2)
                .HasMaxLength(30);

            builder.Property(x => x.Mail2)
                .HasMaxLength(254);

            builder.Property(x => x.CustomerType)
                .HasConversion<int>()
                .IsRequired();

            // Indexes
            builder.HasIndex(x => x.GovernmentId);
            builder.HasIndex(x => x.PassportNo);
            builder.HasIndex(x => x.TaxNo);
            builder.HasIndex(x => x.Telephone1);
            builder.HasIndex(x => x.Telephone2);
            builder.HasIndex(x => x.Mail1);
            builder.HasIndex(x => x.Mail2);
        }
    }
}