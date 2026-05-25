namespace LanguageSchool.Application.Features.Users.DTOs;

public sealed record UserDto
{
    public int Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Username { get; init; }
    public string? Address { get; init; }
    public string? PhoneNumber { get; init; }
    public string? ProfileImagePath { get; init; }
    public int? CityId { get; init; }
    public string? CityName { get; init; }
    public string Role { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
