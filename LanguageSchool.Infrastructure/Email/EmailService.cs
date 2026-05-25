using System.Net;
using System.Net.Mail;
using LanguageSchool.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LanguageSchool.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        try
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
                EnableSsl = _settings.EnableSsl
            };

            var message = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(to);

            await client.SendMailAsync(message, ct);
            _logger.LogInformation("Email sent to {Email} with subject: {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}", to);
            // Don't throw - email failure shouldn't break the flow
            // In production, you might want to queue for retry
        }
    }

    public async Task SendActivationEmailAsync(string to, string activationToken, CancellationToken ct = default)
    {
        var activationUrl = $"{_settings.FrontendBaseUrl}/auth/activate?token={activationToken}";

        var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #1976d2, #1565c0); color: white; padding: 30px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 8px 8px; }}
        .button {{ display: inline-block; background: #1976d2; color: white; padding: 14px 28px; text-decoration: none; border-radius: 8px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Language School</h1>
        </div>
        <div class='content'>
            <h2>Dobrodošli!</h2>
            <p>Hvala vam što ste se registrovali na Language School platformu.</p>
            <p>Molimo kliknite na dugme ispod da aktivirate vaš nalog:</p>
            <p style='text-align: center;'>
                <a href='{activationUrl}' class='button'>Aktiviraj nalog</a>
            </p>
            <p>Ili kopirajte ovaj link u pretraživač:</p>
            <p style='word-break: break-all; color: #1976d2;'>{activationUrl}</p>
            <p><strong>Link ističe za 24 sata.</strong></p>
        </div>
        <div class='footer'>
            <p>Ako niste kreirali ovaj nalog, možete ignorisati ovaj email.</p>
            <p>&copy; {DateTime.UtcNow.Year} Language School. Sva prava zadržana.</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(to, "Aktivirajte vaš Language School nalog", htmlBody, ct);
    }

    public async Task SendPasswordResetEmailAsync(string to, string resetToken, CancellationToken ct = default)
    {
        var resetUrl = $"{_settings.FrontendBaseUrl}/auth/reset-password?token={resetToken}";

        var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #1976d2, #1565c0); color: white; padding: 30px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background: #f9f9f9; padding: 30px; border-radius: 0 0 8px 8px; }}
        .button {{ display: inline-block; background: #1976d2; color: white; padding: 14px 28px; text-decoration: none; border-radius: 8px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 12px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>Language School</h1>
        </div>
        <div class='content'>
            <h2>Reset lozinke</h2>
            <p>Primili smo zahtjev za reset vaše lozinke.</p>
            <p>Kliknite na dugme ispod da postavite novu lozinku:</p>
            <p style='text-align: center;'>
                <a href='{resetUrl}' class='button'>Resetuj lozinku</a>
            </p>
            <p>Ili kopirajte ovaj link u pretraživač:</p>
            <p style='word-break: break-all; color: #1976d2;'>{resetUrl}</p>
            <p><strong>Link ističe za 1 sat.</strong></p>
        </div>
        <div class='footer'>
            <p>Ako niste zatražili reset lozinke, možete ignorisati ovaj email.</p>
            <p>&copy; {DateTime.UtcNow.Year} Language School. Sva prava zadržana.</p>
        </div>
    </div>
</body>
</html>";

        await SendEmailAsync(to, "Reset lozinke - Language School", htmlBody, ct);
    }
}
