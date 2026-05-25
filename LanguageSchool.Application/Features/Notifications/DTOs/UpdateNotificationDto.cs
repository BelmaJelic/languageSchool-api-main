namespace LanguageSchool.Application.Features.Notifications.DTOs;

public sealed record UpdateNotificationDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
}
