using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class SeedHistoryConfiguration
        : BaseEntityConfiguration<SeedHistory>
    {
        public override void Configure(
            EntityTypeBuilder<SeedHistory> builder)
        {
            base.Configure(builder);

            builder.ToTable("SeedHistories");

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(100)
                .UseCollation("Latin1_General_100_CI_AS");

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasIndex(x => x.Code)
                .IsUnique();
        }
    }
}