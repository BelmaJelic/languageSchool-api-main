namespace LanguageSchool.Application.Features.Cities.DTOs;

public sealed record UpdateCityDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int CountryId { get; init; }
}
