namespace LanguageSchool.Application.Features.Cities.DTOs;

public sealed record CreateCityDto
{
    public string Name { get; init; } = string.Empty;
    public int CountryId { get; init; }
}
