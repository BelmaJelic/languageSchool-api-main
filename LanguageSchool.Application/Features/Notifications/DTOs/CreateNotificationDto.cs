namespace LanguageSchool.Application.Features.Notifications.DTOs;

public sealed record CreateNotificationDto
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
}
