using LanguageSchool.Domain.Common;
using LanguageSchool.Domain.Entities.Identity;

namespace LanguageSchool.Domain.Entities.Courses;

/// <summary>
/// Represents a student's enrollment in a course (PrijavaKursa from old project)
/// </summary>
public sealed class CourseEnrollmentEntity : BaseEntity
{
    public DateTime EnrollmentDate { get; set; }  // From DatumPrijave

    // Payment status
    public bool IsPaid { get; set; }
    public DateTime? PaymentDate { get; set; }

    // Foreign keys
    public int StudentId { get; set; }  // From KorisnikId - links to LanguageSchoolUserEntity
    public int CourseId { get; set; }  // From KursId

    // Navigation properties
    public LanguageSchoolUserEntity Student { get; set; } = null!;
    public CourseEntity Course { get; set; } = null!;

    // Validation constraints
    public static class Constraints
    {
        // No specific constraints for this entity
    }
}
