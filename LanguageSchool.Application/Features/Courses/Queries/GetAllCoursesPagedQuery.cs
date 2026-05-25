using LanguageSchool.Application.Features.Courses.DTOs;

namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed class GetAllCoursesPagedQuery : BasePagedQuery<CourseDto>
{
    public string? OrderBy { get; init; }
    public string? OrderDirection { get; init; }
    public int? CategoryId { get; init; }
    public string? SearchTerm { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
}

public sealed class GetAllCoursesPagedQueryHandler : IRequestHandler<GetAllCoursesPagedQuery, PageResult<CourseDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCoursesPagedQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PageResult<CourseDto>> Handle(GetAllCoursesPagedQuery request, CancellationToken ct)
    {
        var query = _context.Courses
            .Where(c => !c.IsDeleted);

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.ProfessorName != null && c.ProfessorName.ToLower().Contains(term)) ||
                (c.Category != null && c.Category.Name.ToLower().Contains(term)));
        }

        // Apply category filter
        if (request.CategoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == request.CategoryId.Value);
        }

        // Apply price filters
        if (request.MinPrice.HasValue)
            query = query.Where(c => c.Price != null && c.Price >= request.MinPrice.Value);
        if (request.MaxPrice.HasValue)
            query = query.Where(c => c.Price != null && c.Price <= request.MaxPrice.Value);

        // Apply sorting
        var isDescending = request.OrderDirection?.ToLower() == "desc";
        query = request.OrderBy?.ToLower() switch
        {
            "name" => isDescending ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            "coursedate" => isDescending ? query.OrderByDescending(c => c.CourseDate) : query.OrderBy(c => c.CourseDate),
            "category" => isDescending ? query.OrderByDescending(c => c.Category!.Name) : query.OrderBy(c => c.Category!.Name),
            "professor" => isDescending ? query.OrderByDescending(c => c.ProfessorName) : query.OrderBy(c => c.ProfessorName),
            "price" => isDescending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price),
            _ => query.OrderByDescending(c => c.CourseDate) // default sort
        };

        // Project to DTO
        var projectedQuery = query.Select(c => new CourseDto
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
        });

        return await PageResult<CourseDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
