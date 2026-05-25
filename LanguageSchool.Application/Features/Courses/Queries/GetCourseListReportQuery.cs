namespace LanguageSchool.Application.Features.Courses.Queries;

public sealed record GetCourseListReportQuery(int? CategoryId = null) : IRequest<byte[]>;

public sealed class GetCourseListReportQueryHandler : IRequestHandler<GetCourseListReportQuery, byte[]>
{
    private readonly IAppDbContext _context;
    private readonly IPdfService _pdfService;

    public GetCourseListReportQueryHandler(IAppDbContext context, IPdfService pdfService)
    {
        _context = context;
        _pdfService = pdfService;
    }

    public async Task<byte[]> Handle(GetCourseListReportQuery request, CancellationToken ct)
    {
        var query = _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Enrollments)
            .Where(c => !c.IsDeleted);

        string? filterCategory = null;
        if (request.CategoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == request.CategoryId.Value);
            var category = await _context.CourseCategories
                .Where(c => c.Id == request.CategoryId.Value)
                .Select(c => c.Name)
                .FirstOrDefaultAsync(ct);
            filterCategory = category;
        }

        var courses = await query
            .OrderBy(c => c.Category!.Name)
            .ThenBy(c => c.CourseDate)
            .Select(c => new CourseReportItem(
                c.Id,
                c.Name,
                c.Category != null ? c.Category.Name : "Bez kategorije",
                c.CourseType,
                c.CourseDate,
                c.ProfessorName,
                c.DurationInHours,
                c.NumberOfClasses,
                c.Enrollments.Count(e => !e.IsDeleted)
            ))
            .ToListAsync(ct);

        var reportData = new CourseListReportData(
            ReportTitle: "Lista svih kurseva",
            GeneratedAt: DateTime.UtcNow,
            FilterCategory: filterCategory,
            Courses: courses
        );

        return _pdfService.GenerateCourseListReport(reportData);
    }
}

public sealed class GetCourseListReportQueryValidator : AbstractValidator<GetCourseListReportQuery>
{
    public GetCourseListReportQueryValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue)
            .WithMessage("Category ID must be greater than 0 if specified.");
    }
}
