namespace LanguageSchool.Application.Abstractions;

public interface IRecaptchaService
{
    Task<bool> ValidateTokenAsync(string? token, CancellationToken ct = default);
}
