using LanguageSchool.Application.Abstractions;
using LanguageSchool.Domain.Entities.Location;
using LanguageSchool.Domain.Entities.Courses;
using LanguageSchool.Domain.Entities.Exams;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    // Identity
    public DbSet<LanguageSchoolUserEntity> Users => Set<LanguageSchoolUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    // Location
    public DbSet<CountryEntity> Countries => Set<CountryEntity>();
    public DbSet<CityEntity> Cities => Set<CityEntity>();

    // Courses
    public DbSet<CourseCategoryEntity> CourseCategories => Set<CourseCategoryEntity>();
    public DbSet<CourseEntity> Courses => Set<CourseEntity>();
    public DbSet<CourseEnrollmentEntity> CourseEnrollments => Set<CourseEnrollmentEntity>();

    // Exams
    public DbSet<ExamEntity> Exams => Set<ExamEntity>();
    public DbSet<ExamRegistrationEntity> ExamRegistrations => Set<ExamRegistrationEntity>();

    // Notifications
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}