using LanguageSchool.Application.Features.CourseCategories.DTOs;

namespace LanguageSchool.Application.Features.CourseCategories.Queries;

public sealed record GetAllCourseCategoriesQuery(
    string? OrderBy = null,
    string? OrderDirection = null) : IRequest<List<CourseCategoryDto>>;

public sealed class GetAllCourseCategoriesQueryHandler : IRequestHandler<GetAllCourseCategoriesQuery, List<CourseCategoryDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCourseCategoriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseCategoryDto>> Handle(GetAllCourseCategoriesQuery request, CancellationToken ct)
    {
        var query = _context.CourseCategories
            .Where(c => !c.IsDeleted);

        // Apply sorting
        var isDescending = request.OrderDirection?.ToLower() == "desc";
        query = request.OrderBy?.ToLower() switch
        {
            "name" => isDescending ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            "isenabled" => isDescending ? query.OrderByDescending(c => c.IsEnabled) : query.OrderBy(c => c.IsEnabled),
            "createdat" => isDescending ? query.OrderByDescending(c => c.CreatedAtUtc) : query.OrderBy(c => c.CreatedAtUtc),
            _ => query.OrderBy(c => c.Name) // default sort
        };

        return await query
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
