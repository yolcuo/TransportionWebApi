using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class RefreshTokenConfiguration
        : BaseEntityConfiguration<RefreshToken>
    {
        public override void Configure(
            EntityTypeBuilder<RefreshToken> builder)
        {
            base.Configure(builder);

            builder.ToTable("RefreshTokens");

            // Properties

            builder.Property(x => x.PersonnelId)
                .IsRequired();

            builder.Property(x => x.SessionId)
                .IsRequired();

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false)
                .UseCollation("Latin1_General_100_BIN2");

            builder.Property(x => x.ExpirationDate)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(x => x.RevokedDate)
                .HasColumnType("datetime2");

            builder.Property(x => x.ReplacedByTokenId)
                .IsRequired(false);

            builder.Property(x => x.CreatedByIp)
                .HasMaxLength(45);

            builder.Property(x => x.RevokedByIp)
                .HasMaxLength(45);

            builder.Property(x => x.UserAgent)
                .HasMaxLength(1000);

            // Relationships

            builder.HasOne(x => x.Personnel)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.PersonnelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReplacedByToken)
                .WithMany()
                .HasForeignKey(x => x.ReplacedByTokenId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.HasIndex(x => x.PersonnelId);

            builder.HasIndex(
                x => x.SessionId,
                "IX_RefreshTokens_SessionId");

            builder.HasIndex(
                x => x.SessionId,
                "IX_RefreshTokens_ActiveSession")
                .IsUnique()
                .HasFilter(
                    "[RevokedDate] IS NULL AND [IsDeleted] = 0");

            builder.HasIndex(x => x.ExpirationDate);

            builder.HasIndex(x => new
            {
                x.PersonnelId,
                x.RevokedDate,
                x.ExpirationDate
            });
        }
    }
}