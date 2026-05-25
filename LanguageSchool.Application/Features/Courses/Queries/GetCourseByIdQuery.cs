using LanguageSchool.Application.Features.Courses.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed record GetCourseByIdQuery(int Id) : IRequest<CourseDto>;

public sealed class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDto>
{
    private readonly IAppDbContext _context;

    public GetCourseByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CourseDto> Handle(GetCourseByIdQuery request, CancellationToken ct)
    {
        var course = await _context.Courses
            .Where(c => c.Id == request.Id && !c.IsDeleted)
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
            .FirstOrDefaultAsync(ct);

        if (course is null)
            throw new NotFoundException(nameof(CourseEntity), request.Id);

        return course;
    }
}
