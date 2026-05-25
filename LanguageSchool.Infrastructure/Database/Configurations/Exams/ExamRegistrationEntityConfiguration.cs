using LanguageSchool.Domain.Entities.Exams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanguageSchool.Infrastructure.Database.Configurations.Exams;

public sealed class ExamRegistrationEntityConfiguration : IEntityTypeConfiguration<ExamRegistrationEntity>
{
    public void Configure(EntityTypeBuilder<ExamRegistrationEntity> b)
    {
        b.ToTable("ExamRegistrations");

        b.HasKey(x => x.Id);

        b.Property(x => x.RegistrationDate)
            .IsRequired();

        b.Property(x => x.StudentId)
            .IsRequired();

        b.Property(x => x.ExamId)
            .IsRequired();

        // Navigation
        b.HasOne(x => x.Exam)
            .WithMany(x => x.Registrations)
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique registration per (StudentId, ExamId), filtered by IsDeleted = 0
        b.HasIndex(x => new { x.StudentId, x.ExamId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
