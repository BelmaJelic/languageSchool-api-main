using LanguageSchool.Domain.Entities.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Courses;

public sealed class CourseCategoryEntityConfiguration : IEntityTypeConfiguration<CourseCategoryEntity>
{
    public void Configure(EntityTypeBuilder<CourseCategoryEntity> b)
    {
        b.ToTable("CourseCategories");

        b.HasKey(x => x.Id);

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CourseCategoryEntity.Constraints.NameMaxLength);

        b.Property(x => x.IsEnabled)
            .HasDefaultValue(true);

        // Navigation
        b.HasMany(x => x.Courses)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
