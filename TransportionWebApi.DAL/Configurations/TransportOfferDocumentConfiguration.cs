using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportOfferDocumentConfiguration
        : BaseEntityConfiguration<TransportOfferDocument>
    {
        public override void Configure(
            EntityTypeBuilder<TransportOfferDocument> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportOfferDocuments");

            builder.Property(x => x.TransportOfferHistoryId)
                .IsRequired();

            builder.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.PdfContent)
                .IsRequired()
                .HasColumnType("varbinary(max)");

            builder.Property(x => x.SnapshotJson)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.SnapshotVersion)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.LanguageCode)
                .IsRequired()
                .HasMaxLength(10)
                .HasDefaultValue("de-DE");

            // Relationships

            builder.HasOne(x => x.TransportOfferHistory)
                .WithOne(x => x.Document)
                .HasForeignKey<TransportOfferDocument>(
                    x => x.TransportOfferHistoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => x.TransportOfferHistoryId)
                .IsUnique();
        }
    }
}