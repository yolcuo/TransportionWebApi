using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class TransportOfferEmailConfiguration
        : BaseEntityConfiguration<TransportOfferEmail>
    {
        public override void Configure(
            EntityTypeBuilder<TransportOfferEmail> builder)
        {
            base.Configure(builder);

            builder.ToTable("TransportOfferEmails");

            builder.Property(x => x.TransportOfferHistoryId)
                .IsRequired();

            builder.Property(x => x.RecipientEmail)
                .IsRequired()
                .HasMaxLength(254);

            builder.Property(x => x.Subject)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.Body)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.SentDate)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.Property(x => x.ErrorMessage)
                .HasMaxLength(2000)
                .IsRequired(false);

            // Relationships

            builder.HasOne(x => x.TransportOfferHistory)
                .WithMany(x => x.Emails)
                .HasForeignKey(x => x.TransportOfferHistoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => x.TransportOfferHistoryId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => new
            {
                x.TransportOfferHistoryId,
                x.CreatedDate
            });

            builder.HasIndex(x => new
            {
                x.Status,
                x.CreatedDate
            });

            builder.Property(x => x.ResolvedDate)
    .HasColumnType("datetime2");

            builder.Property(x => x.ResolvedBy)
                .IsRequired(false);

            builder.Property(x => x.ResolutionNote)
                .HasMaxLength(1000);
        }
    }
}