using LanguageSchool.Domain.Entities.Location;
using LanguageSchool.Domain.Entities.Courses;
using LanguageSchool.Domain.Entities.Exams;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    // Identity
    DbSet<LanguageSchoolUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }

    // Location
    DbSet<CountryEntity> Countries { get; }
    DbSet<CityEntity> Cities { get; }

    // Courses
    DbSet<CourseCategoryEntity> CourseCategories { get; }
    DbSet<CourseEntity> Courses { get; }
    DbSet<CourseEnrollmentEntity> CourseEnrollments { get; }

    // Exams
    DbSet<ExamEntity> Exams { get; }
    DbSet<ExamRegistrationEntity> ExamRegistrations { get; }

    // Notifications
    DbSet<NotificationEntity> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}