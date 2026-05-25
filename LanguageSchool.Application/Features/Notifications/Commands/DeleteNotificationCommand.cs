using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Application.Features.Notifications.Commands;

public sealed record DeleteNotificationCommand(int Id) : IRequest;

public sealed class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand>
{
    private readonly IAppDbContext _context;

    public DeleteNotificationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteNotificationCommand request, CancellationToken ct)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.Id && !n.IsDeleted, ct);

        if (notification == null)
            throw new NotFoundException(nameof(NotificationEntity), request.Id);

        notification.IsDeleted = true;
        notification.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
