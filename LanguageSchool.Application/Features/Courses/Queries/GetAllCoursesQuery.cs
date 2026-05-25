using LanguageSchool.Application.Features.Courses.DTOs;

namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed record GetAllCoursesQuery(
    string? OrderBy = null,
    string? OrderDirection = null) : IRequest<List<CourseDto>>;

public sealed class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, List<CourseDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCoursesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken ct)
    {
        var query = _context.Courses
            .Where(c => !c.IsDeleted);

        // Apply sorting
        var isDescending = request.OrderDirection?.ToLower() == "desc";
        query = request.OrderBy?.ToLower() switch
        {
            "name" => isDescending ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            "coursedate" => isDescending ? query.OrderByDescending(c => c.CourseDate) : query.OrderBy(c => c.CourseDate),
            "category" => isDescending ? query.OrderByDescending(c => c.Category!.Name) : query.OrderBy(c => c.Category!.Name),
            "professor" => isDescending ? query.OrderByDescending(c => c.ProfessorName) : query.OrderBy(c => c.ProfessorName),
            _ => query.OrderByDescending(c => c.CourseDate) // default sort
        };

        return await query
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                CourseDate = c.CourseDate,
                CourseType = c.CourseType,
                NumberOfClasses = c.NumberOfClasses,
                DurationInHours = c.DurationInHours,
                ProfessorName = c.ProfessorName,
                MaxStudents = c.MaxStudents,
                Price = c.Price,
                CategoryId = c.CategoryId,
                CategoryName = c.Category != null ? c.Category.Name : null,
                ProfessorId = c.ProfessorId,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
