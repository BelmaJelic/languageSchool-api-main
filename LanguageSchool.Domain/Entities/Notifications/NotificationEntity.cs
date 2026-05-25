using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Notifications;

/// <summary>
/// Represents a notification/announcement (Obavijest from old project)
/// </summary>
public sealed class NotificationEntity : BaseEntity
{
    public string Title { get; set; } = string.Empty;  // From naslov
    public string Content { get; set; } = string.Empty;  // From tekst

    // Note: BaseEntity already has CreatedAtUtc and ModifiedAtUtc
    // which correspond to datum_kreiranja and datum_update from old project

    // Foreign keys for audit (optional)
    public int? CreatedByUserId { get; set; }  // From evidentiraoKorisnik
    public int? ModifiedByUserId { get; set; }  // From izmijenioKorisnik

    // Navigation properties
    // Note: Will add User navigation properties later if needed

    // Validation constraints
    public static class Constraints
    {
        public const int TitleMaxLength = 200;
        public const int TitleMinLength = 3;
        public const int ContentMaxLength = 5000;
        public const int ContentMinLength = 10;
    }
}
