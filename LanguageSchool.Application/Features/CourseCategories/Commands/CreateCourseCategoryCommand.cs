using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseCategories.Commands;

public sealed record CreateCourseCategoryCommand(string Name, string? Description = null) : IRequest<int>;

public sealed class CreateCourseCategoryCommandValidator : AbstractValidator<CreateCourseCategoryCommand>
{
    public CreateCourseCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(CourseCategoryEntity.Constraints.NameMaxLength);
    }
}

public sealed class CreateCourseCategoryCommandHandler : IRequestHandler<CreateCourseCategoryCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateCourseCategoryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateCourseCategoryCommand request, CancellationToken ct)
    {
        var category = new CourseCategoryEntity
        {
            Name = request.Name,
            Description = request.Description,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.CourseCategories.Add(category);
        await _context.SaveChangesAsync(ct);

        return category.Id;
    }
}
