using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Location;

/// <summary>
/// Represents a city (Grad from old project)
/// </summary>
public sealed class CityEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    // Foreign key
    public int CountryId { get; set; }

    // Navigation properties
    public CountryEntity Country { get; set; } = null!;

    // Validation constraints
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int NameMinLength = 2;
    }
}
