using LanguageSchool.Application.Features.CourseCategories.DTOs;

namespace LanguageSchool.Application.Features.CourseCategories.Queries;

public sealed record GetEnabledCourseCategoriesQuery : IRequest<List<CourseCategoryDto>>;

public sealed class GetEnabledCourseCategoriesQueryHandler : IRequestHandler<GetEnabledCourseCategoriesQuery, List<CourseCategoryDto>>
{
    private readonly IAppDbContext _context;

    public GetEnabledCourseCategoriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseCategoryDto>> Handle(GetEnabledCourseCategoriesQuery request, CancellationToken ct)
    {
        return await _context.CourseCategories
            .Where(c => c.IsEnabled && !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new CourseCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsEnabled = c.IsEnabled,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
