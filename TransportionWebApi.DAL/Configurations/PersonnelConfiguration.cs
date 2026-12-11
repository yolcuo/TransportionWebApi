using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Entities.Entities;

namespace TransportionWebApi.DAL.Configurations
{
    public class PersonnelConfiguration
        : BaseEntityConfiguration<Personnel>
    {
        public override void Configure(
            EntityTypeBuilder<Personnel> builder)
        {
            base.Configure(builder);

            builder.ToTable("Personnels");

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.GovernmentId)
                .HasMaxLength(50);

            builder.Property(x => x.PassportNo)
                .HasMaxLength(50);

            builder.Property(x => x.Gender)
                .HasConversion<int>();

            builder.Property(x => x.BirthDay)
                .HasColumnType("date");

            builder.Property(x => x.DialCode)
                .HasMaxLength(10);

            builder.Property(x => x.Telephone)
                .HasMaxLength(30);

            builder.Property(x => x.Mail)
                .HasMaxLength(254);

            builder.Property(x => x.Title)
                .HasMaxLength(100);

            // Authentication

            builder.Property(x => x.Username)
                .HasMaxLength(100)
                .UseCollation("Latin1_General_100_CI_AS")
                .IsRequired(false);

            builder.Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired(false);

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.LastLoginDate)
                .HasColumnType("datetime2");

            builder.Property(x => x.FailedLoginCount)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(x => x.LockoutEndDate)
                .HasColumnType("datetime2");

            builder.Property(x => x.MustChangePassword)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(x => x.PasswordChangedDate)
                .HasColumnType("datetime2");

            // Indexes

            builder.HasIndex(x => x.Username)
                .IsUnique()
                .HasFilter(
                    "[Username] IS NOT NULL AND [IsDeleted] = 0");
            builder.Property(x => x.PreferredLanguage)
    .IsRequired()
    .HasMaxLength(10)
    .IsUnicode(false)
    .HasDefaultValue(SupportedLanguages.Default);
        }
    }
}