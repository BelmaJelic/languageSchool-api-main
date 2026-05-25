namespace LanguageSchool.Application.Features.Countries.DTOs;

public sealed record UpdateCountryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
