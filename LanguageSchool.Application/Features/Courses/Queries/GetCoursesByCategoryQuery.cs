using LanguageSchool.Application.Features.Courses.DTOs;

namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed record GetCoursesByCategoryQuery(int CategoryId) : IRequest<List<CourseDto>>;

public sealed class GetCoursesByCategoryQueryHandler : IRequestHandler<GetCoursesByCategoryQuery, List<CourseDto>>
{
    private readonly IAppDbContext _context;

    public GetCoursesByCategoryQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> Handle(GetCoursesByCategoryQuery request, CancellationToken ct)
    {
        return await _context.Courses
            .Where(c => c.CategoryId == request.CategoryId && !c.IsDeleted)
            .OrderByDescending(c => c.CourseDate)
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
