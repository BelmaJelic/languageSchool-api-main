namespace LanguageSchool.Infrastructure.Recaptcha;

public class RecaptchaSettings
{
    public const string SectionName = "Recaptcha";

    public string SiteKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public bool Enabled { get; set; } = false;
    public double MinimumScore { get; set; } = 0.5;
}
