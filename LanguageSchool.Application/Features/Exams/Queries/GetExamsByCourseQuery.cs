using LanguageSchool.Application.Features.Exams.DTOs;

namespace LanguageSchool.Application.Features.Exams.Queries;

public sealed record GetExamsByCourseQuery(int CourseId) : IRequest<List<ExamDto>>;

public sealed class GetExamsByCourseQueryHandler : IRequestHandler<GetExamsByCourseQuery, List<ExamDto>>
{
    private readonly IAppDbContext _context;

    public GetExamsByCourseQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExamDto>> Handle(GetExamsByCourseQuery request, CancellationToken ct)
    {
        return await _context.Exams
            .Where(e => e.CourseId == request.CourseId && !e.IsDeleted)
            .OrderByDescending(e => e.ExamDate)
            .Select(e => new ExamDto
            {
                Id = e.Id,
                Name = e.Name,
                ExamDate = e.ExamDate,
                CourseId = e.CourseId,
                CourseName = null,
                CreatedAtUtc = e.CreatedAtUtc,
                ModifiedAtUtc = e.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
