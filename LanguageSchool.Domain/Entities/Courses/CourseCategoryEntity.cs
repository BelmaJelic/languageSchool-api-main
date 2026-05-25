using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Courses;

/// <summary>
/// Represents a course category (KategorijaKursa from old project)
/// </summary>
public sealed class CourseCategoryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsEnabled { get; set; } = true;

    // Navigation properties
    public ICollection<CourseEntity> Courses { get; private set; } = new List<CourseEntity>();

    // Validation constraints
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int NameMinLength = 2;
    }
}
