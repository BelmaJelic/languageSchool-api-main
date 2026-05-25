using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseCategories.Commands;

public sealed record DeleteCourseCategoryCommand(int Id) : IRequest;

public sealed class DeleteCourseCategoryCommandHandler : IRequestHandler<DeleteCourseCategoryCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCourseCategoryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCourseCategoryCommand request, CancellationToken ct)
    {
        var category = await _context.CourseCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (category is null)
            throw new NotFoundException(nameof(CourseCategoryEntity), request.Id);

        category.IsDeleted = true;
        category.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
