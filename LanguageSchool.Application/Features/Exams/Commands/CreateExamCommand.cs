using LanguageSchool.Application.Features.Exams.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Exams.Commands;

public sealed record CreateExamCommand(CreateExamDto Dto) : IRequest<int>;

public sealed class CreateExamCommandValidator : AbstractValidator<CreateExamCommand>
{
    public CreateExamCommandValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Exam name is required")
            .MaximumLength(ExamEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Dto.ExamDate)
            .NotEmpty().WithMessage("Exam date is required");

        RuleFor(x => x.Dto.CourseId)
            .GreaterThan(0).WithMessage("Course ID must be greater than 0");
    }
}

public sealed class CreateExamCommandHandler : IRequestHandler<CreateExamCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateExamCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateExamCommand request, CancellationToken ct)
    {
        // Verify Course exists
        var courseExists = await _context.Courses
            .AnyAsync(c => c.Id == request.Dto.CourseId && !c.IsDeleted, ct);

        if (!courseExists)
            throw new NotFoundException(nameof(CourseEntity), request.Dto.CourseId);

        var exam = new ExamEntity
        {
            Name = request.Dto.Name,
            ExamDate = request.Dto.ExamDate,
            CourseId = request.Dto.CourseId,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Exams.Add(exam);
        await _context.SaveChangesAsync(ct);

        return exam.Id;
    }
}
