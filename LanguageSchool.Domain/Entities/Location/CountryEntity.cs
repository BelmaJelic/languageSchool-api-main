using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Location;

/// <summary>
/// Represents a country (Drzava from old project)
/// </summary>
public sealed class CountryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<CityEntity> Cities { get; private set; } = new List<CityEntity>();

    // Validation constraints
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int NameMinLength = 2;
    }
}
