using LanguageSchool.Domain.Common;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Domain.Entities.Courses;

/// <summary>
/// Represents a language course (Kurs from old project)
/// </summary>
public sealed class CourseEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CourseDate { get; set; }  // From Datum
    public string? CourseType { get; set; }  // From Vrsta
    public int? NumberOfClasses { get; set; }  // From BrojCasova
    public int? DurationInHours { get; set; }  // From VrijemeTrajanja
    public string? ProfessorName { get; set; }  // From ImeProfesora (temporary until we link to User)
    public int? MaxStudents { get; set; }
    public decimal? Price { get; set; }

    // Foreign keys
    public int? CategoryId { get; set; }
    public int? ProfessorId { get; set; }  // Will link to LanguageSchoolUserEntity

    // Navigation properties
    public CourseCategoryEntity? Category { get; set; }
    public ICollection<CourseEnrollmentEntity> Enrollments { get; private set; } = new List<CourseEnrollmentEntity>();
    public ICollection<ExamEntity> Exams { get; private set; } = new List<ExamEntity>();

    // Validation constraints
    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int NameMinLength = 3;
        public const int CourseTypeMaxLength = 100;
        public const int ProfessorNameMaxLength = 150;
    }
}
