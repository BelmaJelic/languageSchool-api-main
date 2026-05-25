using LanguageSchool.Application.Features.Notifications.DTOs;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Application.Features.Notifications.Commands;

public sealed record CreateNotificationCommand(CreateNotificationDto Dto) : IRequest<int>;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.Dto.Title)
            .NotEmpty().WithMessage("Notification title is required")
            .MinimumLength(NotificationEntity.Constraints.TitleMinLength)
            .MaximumLength(NotificationEntity.Constraints.TitleMaxLength);

        RuleFor(x => x.Dto.Content)
            .NotEmpty().WithMessage("Notification content is required")
            .MinimumLength(NotificationEntity.Constraints.ContentMinLength)
            .MaximumLength(NotificationEntity.Constraints.ContentMaxLength);
    }
}

public sealed class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateNotificationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateNotificationCommand request, CancellationToken ct)
    {
        var notification = new NotificationEntity
        {
            Title = request.Dto.Title,
            Content = request.Dto.Content,
            CreatedAtUtc = DateTime.UtcNow
            // TODO: Set CreatedByUserId from authenticated user context when auth is ready
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync(ct);

        return notification.Id;
    }
}
