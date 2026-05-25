using LanguageSchool.Application.Features.Notifications.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Application.Features.Notifications.Commands;

public sealed record UpdateNotificationCommand(UpdateNotificationDto Dto) : IRequest;

public sealed class UpdateNotificationCommandValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Notification ID must be greater than 0");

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

public sealed class UpdateNotificationCommandHandler : IRequestHandler<UpdateNotificationCommand>
{
    private readonly IAppDbContext _context;

    public UpdateNotificationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateNotificationCommand request, CancellationToken ct)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.Dto.Id && !n.IsDeleted, ct);

        if (notification == null)
            throw new NotFoundException(nameof(NotificationEntity), request.Dto.Id);

        notification.Title = request.Dto.Title;
        notification.Content = request.Dto.Content;
        notification.ModifiedAtUtc = DateTime.UtcNow;
        // TODO: Set ModifiedByUserId from authenticated user context when auth is ready

        await _context.SaveChangesAsync(ct);
    }
}
