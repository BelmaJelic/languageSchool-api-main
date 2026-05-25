namespace LanguageSchool.Application.Features.Countries.DTOs;

public sealed record CountryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
