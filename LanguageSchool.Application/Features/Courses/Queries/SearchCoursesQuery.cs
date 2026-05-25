using LanguageSchool.Application.Features.Courses.DTOs;

namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed record SearchCoursesQuery(string? SearchTerm, int MaxResults = 10) : IRequest<List<CourseSearchResultDto>>;

public sealed class CourseSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public DateTime? CourseDate { get; set; }
}

public sealed class SearchCoursesQueryHandler : IRequestHandler<SearchCoursesQuery, List<CourseSearchResultDto>>
{
    private readonly IAppDbContext _context;

    public SearchCoursesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseSearchResultDto>> Handle(SearchCoursesQuery request, CancellationToken ct)
    {
        var query = _context.Courses
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.Category != null && c.Category.Name.ToLower().Contains(term)) ||
                (c.ProfessorName != null && c.ProfessorName.ToLower().Contains(term)));
        }

        return await query
            .OrderBy(c => c.Name)
            .Take(request.MaxResults)
            .Select(c => new CourseSearchResultDto
            {
                Id = c.Id,
                Name = c.Name,
                CategoryName = c.Category != null ? c.Category.Name : null,
                CourseDate = c.CourseDate
            })
            .ToListAsync(ct);
    }
}
