using LanguageSchool.Application.Features.Notifications.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Notifications;

namespace LanguageSchool.Application.Features.Notifications.Queries;

public sealed record GetNotificationByIdQuery(int Id) : IRequest<NotificationDto>;

public sealed class GetNotificationByIdQueryHandler : IRequestHandler<GetNotificationByIdQuery, NotificationDto>
{
    private readonly IAppDbContext _context;

    public GetNotificationByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<NotificationDto> Handle(GetNotificationByIdQuery request, CancellationToken ct)
    {
        var notification = await _context.Notifications
            .Where(n => n.Id == request.Id && !n.IsDeleted)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                CreatedByUserId = n.CreatedByUserId,
                ModifiedByUserId = n.ModifiedByUserId,
                CreatedAtUtc = n.CreatedAtUtc,
                ModifiedAtUtc = n.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (notification is null)
            throw new NotFoundException(nameof(NotificationEntity), request.Id);

        return notification;
    }
}
