using LanguageSchool.Application.Features.Notifications.DTOs;

namespace LanguageSchool.Application.Features.Notifications.Queries;

public sealed record GetAllNotificationsQuery(
    string? OrderBy = null,
    string? OrderDirection = null) : IRequest<List<NotificationDto>>;

public sealed class GetAllNotificationsQueryHandler : IRequestHandler<GetAllNotificationsQuery, List<NotificationDto>>
{
    private readonly IAppDbContext _context;

    public GetAllNotificationsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationDto>> Handle(GetAllNotificationsQuery request, CancellationToken ct)
    {
        var query = _context.Notifications
            .Where(n => !n.IsDeleted);

        // Apply sorting
        var isDescending = request.OrderDirection?.ToLower() == "desc";
        query = request.OrderBy?.ToLower() switch
        {
            "title" => isDescending ? query.OrderByDescending(n => n.Title) : query.OrderBy(n => n.Title),
            "createdat" => isDescending ? query.OrderByDescending(n => n.CreatedAtUtc) : query.OrderBy(n => n.CreatedAtUtc),
            _ => query.OrderByDescending(n => n.CreatedAtUtc) // default sort
        };

        return await query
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
            .ToListAsync(ct);
    }
}
