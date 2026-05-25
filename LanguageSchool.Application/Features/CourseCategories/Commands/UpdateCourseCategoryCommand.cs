using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseCategories.Commands;

public sealed record UpdateCourseCategoryCommand(int Id, string Name, string? Description = null) : IRequest;

public sealed class UpdateCourseCategoryCommandValidator : AbstractValidator<UpdateCourseCategoryCommand>
{
    public UpdateCourseCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(CourseCategoryEntity.Constraints.NameMaxLength);
    }
}

public sealed class UpdateCourseCategoryCommandHandler : IRequestHandler<UpdateCourseCategoryCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCourseCategoryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCourseCategoryCommand request, CancellationToken ct)
    {
        var category = await _context.CourseCategories
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (category is null)
            throw new NotFoundException(nameof(CourseCategoryEntity), request.Id);

        category.Name = request.Name;
        category.Description = request.Description;
        category.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
