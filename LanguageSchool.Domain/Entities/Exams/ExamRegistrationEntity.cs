using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Exams;

/// <summary>
/// Represents a student's registration for an exam (PrijavaIspita from old project)
/// </summary>
public sealed class ExamRegistrationEntity : BaseEntity
{
    public DateTime RegistrationDate { get; set; }  // From DatumPrijave

    // Foreign keys
    public int StudentId { get; set; }  // From KorisnikId - links to LanguageSchoolUserEntity
    public int ExamId { get; set; }  // From IspitId

    // Navigation properties
    public ExamEntity Exam { get; set; } = null!;

    // Validation constraints
    public static class Constraints
    {
        // No specific constraints for this entity
    }
}
