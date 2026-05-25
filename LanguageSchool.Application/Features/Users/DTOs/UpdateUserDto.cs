namespace LanguageSchool.Application.Features.Users.DTOs;

public sealed record UpdateUserDto
{
    public int Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Username { get; init; }
    public string? Address { get; init; }
    public string? PhoneNumber { get; init; }
    public int? CityId { get; init; }
    /// <summary>If true, set CityId to NULL (explicit clear). Distinguishes "not sent" from "set to null".</summary>
    public bool ClearCity { get; init; }
}
