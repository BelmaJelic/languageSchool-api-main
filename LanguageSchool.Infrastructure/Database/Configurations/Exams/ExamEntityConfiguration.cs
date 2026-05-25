using LanguageSchool.Domain.Entities.Exams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Exams;

public sealed class ExamEntityConfiguration : IEntityTypeConfiguration<ExamEntity>
{
    public void Configure(EntityTypeBuilder<ExamEntity> b)
    {
        b.ToTable("Exams");

        b.HasKey(x => x.Id);

        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ExamEntity.Constraints.NameMaxLength);

        b.Property(x => x.ExamDate)
            .IsRequired();

        b.Property(x => x.CourseId)
            .IsRequired();

        // Navigation
        b.HasMany(x => x.Registrations)
            .WithOne(x => x.Exam)
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        // Note: Course relationship will be configured when CourseEntity is fully set up
        // b.HasOne<CourseEntity>()
        //     .WithMany()
        //     .HasForeignKey(x => x.CourseId)
        //     .OnDelete(DeleteBehavior.Restrict);
    }
}
