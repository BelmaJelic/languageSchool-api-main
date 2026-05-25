using LanguageSchool.Domain.Entities.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Notifications;

public sealed class NotificationEntityConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> b)
    {
        b.ToTable("Notifications");

        b.HasKey(x => x.Id);

        b.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.TitleMaxLength);

        b.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(NotificationEntity.Constraints.ContentMaxLength);

        // Navigation
        // Note: User relationships for CreatedByUserId and ModifiedByUserId will be configured later
        // b.HasOne<LanguageSchoolUserEntity>()
        //     .WithMany()
        //     .HasForeignKey(x => x.CreatedByUserId)
        //     .OnDelete(DeleteBehavior.SetNull);

        // b.HasOne<LanguageSchoolUserEntity>()
        //     .WithMany()
        //     .HasForeignKey(x => x.ModifiedByUserId)
        //     .OnDelete(DeleteBehavior.SetNull);
    }
}
