namespace LanguageSchool.Application.Abstractions;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
    Task SendActivationEmailAsync(string to, string activationToken, CancellationToken ct = default);
    Task SendPasswordResetEmailAsync(string to, string resetToken, CancellationToken ct = default);
}
