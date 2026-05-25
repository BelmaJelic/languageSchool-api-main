using LanguageSchool.Application.Features.Exams.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Exams.Commands;

public sealed record UpdateExamCommand(UpdateExamDto Dto) : IRequest;

public sealed class UpdateExamCommandValidator : AbstractValidator<UpdateExamCommand>
{
    public UpdateExamCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Exam ID must be greater than 0");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Exam name is required")
            .MaximumLength(ExamEntity.Constraints.NameMaxLength);

        RuleFor(x => x.Dto.ExamDate)
            .NotEmpty().WithMessage("Exam date is required");

        RuleFor(x => x.Dto.CourseId)
            .GreaterThan(0).WithMessage("Course ID must be greater than 0");
    }
}

public sealed class UpdateExamCommandHandler : IRequestHandler<UpdateExamCommand>
{
    private readonly IAppDbContext _context;

    public UpdateExamCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateExamCommand request, CancellationToken ct)
    {
        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && !e.IsDeleted, ct);

        if (exam == null)
            throw new NotFoundException(nameof(ExamEntity), request.Dto.Id);

        // Verify Course exists if changed
        if (exam.CourseId != request.Dto.CourseId)
        {
            var courseExists = await _context.Courses
                .AnyAsync(c => c.Id == request.Dto.CourseId && !c.IsDeleted, ct);

            if (!courseExists)
                throw new NotFoundException(nameof(CourseEntity), request.Dto.CourseId);
        }

        exam.Name = request.Dto.Name;
        exam.ExamDate = request.Dto.ExamDate;
        exam.CourseId = request.Dto.CourseId;
        exam.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
