namespace LanguageSchool.Infrastructure.Email;

public class EmailSettings
{
    public const string SectionName = "Email";

    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
    public string SmtpUsername { get; set; } = string.Empty;
    public string SmtpPassword { get; set; } = string.Empty;
    public string FromEmail { get; set; } = "noreply@languageschool.local";
    public string FromName { get; set; } = "Language School";
    public string FrontendBaseUrl { get; set; } = "http://localhost:4200";
    public bool EnableSsl { get; set; } = true;
}
