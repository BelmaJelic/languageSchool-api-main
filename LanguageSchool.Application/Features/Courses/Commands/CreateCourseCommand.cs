using LanguageSchool.Application.Features.Courses.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Courses.Commands;

public sealed record CreateCourseCommand(CreateCourseDto Dto) : IRequest<int>;

public sealed class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Course name is required")
            .MinimumLength(CourseEntity.Constraints.NameMinLength)
                .WithMessage($"Course name must be at least {CourseEntity.Constraints.NameMinLength} characters")
            .MaximumLength(CourseEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Dto.CourseDate)
            .NotEmpty().WithMessage("Course date is required");

        RuleFor(x => x.Dto.CourseType)
            .MaximumLength(CourseEntity.Constraints.CourseTypeMaxLength)
            .When(x => !string.IsNullOrEmpty(x.Dto.CourseType));

        RuleFor(x => x.Dto.ProfessorName)
            .MaximumLength(CourseEntity.Constraints.ProfessorNameMaxLength)
            .When(x => !string.IsNullOrEmpty(x.Dto.ProfessorName));

        RuleFor(x => x.Dto.NumberOfClasses)
            .GreaterThan(0).WithMessage("Number of classes must be greater than 0")
            .When(x => x.Dto.NumberOfClasses.HasValue);

        RuleFor(x => x.Dto.DurationInHours)
            .GreaterThan(0).WithMessage("Duration must be greater than 0")
            .When(x => x.Dto.DurationInHours.HasValue);

        RuleFor(x => x.Dto.CategoryId)
            .GreaterThan(0).WithMessage("Category ID must be greater than 0")
            .When(x => x.Dto.CategoryId.HasValue);
    }
}

public sealed class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateCourseCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateCourseCommand request, CancellationToken ct)
    {
        // Verify Category exists if provided
        if (request.Dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.CourseCategories
                .AnyAsync(c => c.Id == request.Dto.CategoryId.Value && !c.IsDeleted, ct);

            if (!categoryExists)
                throw new NotFoundException(nameof(CourseCategoryEntity), request.Dto.CategoryId.Value);
        }

        var course = new CourseEntity
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            CourseDate = request.Dto.CourseDate,
            CourseType = request.Dto.CourseType,
            NumberOfClasses = request.Dto.NumberOfClasses,
            DurationInHours = request.Dto.DurationInHours,
            ProfessorName = request.Dto.ProfessorName,
            MaxStudents = request.Dto.MaxStudents,
            Price = request.Dto.Price,
            CategoryId = request.Dto.CategoryId,
            ProfessorId = request.Dto.ProfessorId,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync(ct);

        return course.Id;
    }
}
