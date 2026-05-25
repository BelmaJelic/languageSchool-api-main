using LanguageSchool.Application.Features.Exams.DTOs;

namespace LanguageSchool.Application.Features.Exams.Queries;

public sealed record GetAllExamsQuery(
    string? OrderBy = null,
    string? OrderDirection = null) : IRequest<List<ExamDto>>;

public sealed class GetAllExamsQueryHandler : IRequestHandler<GetAllExamsQuery, List<ExamDto>>
{
    private readonly IAppDbContext _context;

    public GetAllExamsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExamDto>> Handle(GetAllExamsQuery request, CancellationToken ct)
    {
        var query = _context.Exams
            .Where(e => !e.IsDeleted);

        // Apply sorting
        var isDescending = request.OrderDirection?.ToLower() == "desc";
        query = request.OrderBy?.ToLower() switch
        {
            "name" => isDescending ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
            "examdate" => isDescending ? query.OrderByDescending(e => e.ExamDate) : query.OrderBy(e => e.ExamDate),
            "course" => isDescending ? query.OrderByDescending(e => e.Course!.Name) : query.OrderBy(e => e.Course!.Name),
            _ => query.OrderByDescending(e => e.ExamDate) // default sort
        };

        return await query
            .Select(e => new ExamDto
            {
                Id = e.Id,
                Name = e.Name,
                ExamDate = e.ExamDate,
                CourseId = e.CourseId,
                CourseName = e.Course != null ? e.Course.Name : null,
                CreatedAtUtc = e.CreatedAtUtc,
                ModifiedAtUtc = e.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
