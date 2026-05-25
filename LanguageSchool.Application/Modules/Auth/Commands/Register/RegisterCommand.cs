namespace LanguageSchool.Application.Modules.Auth.Commands.Register;

/// <summary>
/// Command for user registration.
/// </summary>
public sealed class RegisterCommand : IRequest<RegisterCommandDto>
{
    /// <summary>
    /// User's email.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// User's password.
    /// </summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// User's first name.
    /// </summary>
    public string Firstname { get; init; } = string.Empty;

    /// <summary>
    /// User's last name.
    /// </summary>
    public string Lastname { get; init; } = string.Empty;

    /// <summary>
    /// Optional username.
    /// </summary>
    public string? Username { get; init; }

    /// <summary>
    /// Optional phone number.
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Optional address.
    /// </summary>
    public string? Address { get; init; }

    /// <summary>
    /// (Optional) Client "fingerprint" / device identifier for device-bound refresh tokens.
    /// </summary>
    public string? Fingerprint { get; init; }

    /// <summary>
    /// (Optional) reCAPTCHA token for bot protection.
    /// </summary>
    public string? RecaptchaToken { get; init; }
}
