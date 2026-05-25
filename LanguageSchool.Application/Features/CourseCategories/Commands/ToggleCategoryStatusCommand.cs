using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseCategories.Commands;

public sealed record ToggleCategoryStatusCommand(int Id) : IRequest;

public sealed class ToggleCategoryStatusCommandHandler : IRequestHandler<ToggleCategoryStatusCommand>
{
    private readonly IAppDbContext _context;

    public ToggleCategoryStatusCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(ToggleCategoryStatusCommand request, CancellationToken ct)
    {
        var category = await _context.CourseCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (category is null)
            throw new NotFoundException(nameof(CourseCategoryEntity), request.Id);

        category.IsEnabled = !category.IsEnabled;
        category.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
