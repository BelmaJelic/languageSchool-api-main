namespace LanguageSchool.Application.Modules.Auth.Commands.Register;

/// <summary>
/// Response DTO for successful registration.
/// </summary>
public sealed class RegisterCommandDto
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
}
