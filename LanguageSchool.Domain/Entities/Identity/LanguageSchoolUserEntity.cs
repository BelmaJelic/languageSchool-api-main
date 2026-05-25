// LanguageSchoolUserEntity.cs
using LanguageSchool.Domain.Common;

namespace LanguageSchool.Domain.Entities.Identity;

/// <summary>
/// Represents a user in the language school system.
/// Can be a Student, Professor, or Administrator based on role flags.
/// </summary>
public sealed class LanguageSchoolUserEntity : BaseEntity
{
    // Base user properties
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    // Role flags (from original template)
    public bool IsAdmin { get; set; }
    public bool IsManager { get; set; }  // Can be used for Professor role
    public bool IsEmployee { get; set; }  // Can be used for Student role

    public int TokenVersion { get; set; } = 0;// For global revocation
    public bool IsEnabled { get; set; }

    // Email verification
    public string? EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }
    public bool IsEmailVerified { get; set; }

    // Password reset
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }

    // Additional properties from old project
    public string? Username { get; set; }  // From KorisnickiNalog.KorisnickoIme
    public string? ProfileImagePath { get; set; }  // From KorisnickiNalog.SlikaKorisnika
    public string? Address { get; set; }  // From Korisnik.Adresa
    public string? PhoneNumber { get; set; }  // From Korisnik.BrojTelefona

    // Foreign key to City
    public int? CityId { get; set; }

    // Navigation properties
    public Location.CityEntity? City { get; set; }
    public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();

    // Validation constraints
    public static class Constraints
    {
        public const int UsernameMaxLength = 50;
        public const int FirstnameMaxLength = 100;
        public const int LastnameMaxLength = 100;
        public const int EmailMaxLength = 150;
        public const int AddressMaxLength = 250;
        public const int PhoneMaxLength = 20;
        public const int ProfileImagePathMaxLength = 500;
    }
}