using LanguageSchool.Domain.Entities.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Courses;

public sealed class CourseEntityConfiguration : IEntityTypeConfiguration<CourseEntity>
{
    public void Configure(EntityTypeBuilder<CourseEntity> b)
    {
        b.ToTable("Courses");

        b.HasKey(x => x.Id);

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CourseEntity.Constraints.NameMaxLength);

        b.Property(x => x.CourseDate)
            .IsRequired();

        b.Property(x => x.CourseType)
            .HasMaxLength(CourseEntity.Constraints.CourseTypeMaxLength);

        b.Property(x => x.ProfessorName)
            .HasMaxLength(CourseEntity.Constraints.ProfessorNameMaxLength);

        // Navigation
        b.HasOne(x => x.Category)
            .WithMany(x => x.Courses)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        b.HasMany(x => x.Enrollments)
            .WithOne(x => x.Course)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
