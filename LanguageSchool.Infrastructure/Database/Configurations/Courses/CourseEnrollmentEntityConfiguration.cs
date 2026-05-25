using LanguageSchool.Domain.Entities.Courses;
using LanguageSchool.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Courses;

public sealed class CourseEnrollmentEntityConfiguration : IEntityTypeConfiguration<CourseEnrollmentEntity>
{
    public void Configure(EntityTypeBuilder<CourseEnrollmentEntity> b)
    {
        b.ToTable("CourseEnrollments");

        b.HasKey(x => x.Id);

        b.Property(x => x.EnrollmentDate)
            .IsRequired();

        b.Property(x => x.IsPaid)
            .IsRequired()
            .HasDefaultValue(false);

        b.Property(x => x.PaymentDate)
            .IsRequired(false);

        b.Property(x => x.StudentId)
            .IsRequired();

        b.Property(x => x.CourseId)
            .IsRequired();

        // Navigation - Course
        b.HasOne(x => x.Course)
            .WithMany(x => x.Enrollments)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        // Navigation - Student
        b.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique enrollment per (StudentId, CourseId), filtered by IsDeleted = 0
        b.HasIndex(x => new { x.StudentId, x.CourseId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
