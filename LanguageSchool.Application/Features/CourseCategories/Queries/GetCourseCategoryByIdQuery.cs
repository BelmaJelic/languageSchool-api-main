using LanguageSchool.Application.Features.CourseCategories.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseCategories.Queries;

public sealed record GetCourseCategoryByIdQuery(int Id) : IRequest<CourseCategoryDto>;

public sealed class GetCourseCategoryByIdQueryHandler : IRequestHandler<GetCourseCategoryByIdQuery, CourseCategoryDto>
{
    private readonly IAppDbContext _context;

    public GetCourseCategoryByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CourseCategoryDto> Handle(GetCourseCategoryByIdQuery request, CancellationToken ct)
    {
        var category = await _context.CourseCategories
            .Where(c => c.Id == request.Id && !c.IsDeleted)
            .Select(c => new CourseCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsEnabled = c.IsEnabled,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (category is null)
            throw new NotFoundException(nameof(CourseCategoryEntity), request.Id);

        return category;
    }
}
