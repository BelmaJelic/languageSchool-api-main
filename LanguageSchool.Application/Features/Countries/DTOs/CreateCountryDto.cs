namespace LanguageSchool.Application.Features.Countries.DTOs;

public sealed record CreateCountryDto
{
    public string Name { get; init; } = string.Empty;
}
