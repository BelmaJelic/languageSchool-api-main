namespace LanguageSchool.Application.Features.Notifications.DTOs;

public sealed record NotificationDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public int? CreatedByUserId { get; init; }
    public int? ModifiedByUserId { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
