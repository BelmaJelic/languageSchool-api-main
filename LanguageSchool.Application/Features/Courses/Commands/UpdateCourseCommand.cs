using LanguageSchool.Application.Features.Courses.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Courses.Commands;

public sealed record UpdateCourseCommand(UpdateCourseDto Dto) : IRequest;

public sealed class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Course ID must be greater than 0");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Course name is required")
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

public sealed class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCourseCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCourseCommand request, CancellationToken ct)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == request.Dto.Id && !c.IsDeleted, ct);

        if (course == null)
            throw new NotFoundException(nameof(CourseEntity), request.Dto.Id);

        // Verify Category exists if provided and changed
        if (request.Dto.CategoryId.HasValue && course.CategoryId != request.Dto.CategoryId)
        {
            var categoryExists = await _context.CourseCategories
                .AnyAsync(c => c.Id == request.Dto.CategoryId.Value && !c.IsDeleted, ct);

            if (!categoryExists)
                throw new NotFoundException(nameof(CourseCategoryEntity), request.Dto.CategoryId.Value);
        }

        course.Name = request.Dto.Name;
        course.Description = request.Dto.Description;
        course.CourseDate = request.Dto.CourseDate;
        course.CourseType = request.Dto.CourseType;
        course.NumberOfClasses = request.Dto.NumberOfClasses;
        course.DurationInHours = request.Dto.DurationInHours;
        course.ProfessorName = request.Dto.ProfessorName;
        course.MaxStudents = request.Dto.MaxStudents;
        course.Price = request.Dto.Price;
        course.CategoryId = request.Dto.CategoryId;
        course.ProfessorId = request.Dto.ProfessorId;
        course.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
