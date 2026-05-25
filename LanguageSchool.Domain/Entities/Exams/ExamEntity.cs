using LanguageSchool.Domain.Common;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Domain.Entities.Exams;

/// <summary>
/// Represents an exam (Ispit from old project)
/// </summary>
public sealed class ExamEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }  // From DatumIspita

    // Foreign keys
    public int CourseId { get; set; }  // From KursId

    // Navigation properties
    public CourseEntity? Course { get; set; }
    public ICollection<ExamRegistrationEntity> Registrations { get; private set; } = new List<ExamRegistrationEntity>();

    // Validation constraints
    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int NameMinLength = 3;
    }
}
