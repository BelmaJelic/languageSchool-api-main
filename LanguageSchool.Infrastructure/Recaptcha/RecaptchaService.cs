using System.Text.Json;
using LanguageSchool.Application.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LanguageSchool.Infrastructure.Recaptcha;

public class RecaptchaService : IRecaptchaService
{
    private readonly RecaptchaSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<RecaptchaService> _logger;

    public RecaptchaService(
        IOptions<RecaptchaSettings> settings,
        HttpClient httpClient,
        ILogger<RecaptchaService> logger)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> ValidateTokenAsync(string? token, CancellationToken ct = default)
    {
        if (!_settings.Enabled)
        {
            _logger.LogDebug("reCAPTCHA is disabled, skipping validation");
            return true;
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogWarning("reCAPTCHA token is empty");
            return false;
        }

        try
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "secret", _settings.SecretKey },
                { "response", token }
            });

            var response = await _httpClient.PostAsync(
                "https://www.google.com/recaptcha/api/siteverify",
                content,
                ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("reCAPTCHA API returned {StatusCode}", response.StatusCode);
                return false;
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            var result = JsonSerializer.Deserialize<RecaptchaResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result is null)
            {
                _logger.LogWarning("Failed to deserialize reCAPTCHA response");
                return false;
            }

            if (!result.Success)
            {
                _logger.LogWarning("reCAPTCHA validation failed: {Errors}",
                    string.Join(", ", result.ErrorCodes ?? []));
                return false;
            }

            if (result.Score.HasValue && result.Score < _settings.MinimumScore)
            {
                _logger.LogWarning("reCAPTCHA score {Score} is below minimum {MinScore}",
                    result.Score, _settings.MinimumScore);
                return false;
            }

            _logger.LogDebug("reCAPTCHA validation successful, score: {Score}", result.Score);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating reCAPTCHA token");
            return false;
        }
    }

    private class RecaptchaResponse
    {
        public bool Success { get; set; }
        public double? Score { get; set; }
        public string? Action { get; set; }
        public DateTime? ChallengeTs { get; set; }
        public string? Hostname { get; set; }
        public string[]? ErrorCodes { get; set; }
    }
}
