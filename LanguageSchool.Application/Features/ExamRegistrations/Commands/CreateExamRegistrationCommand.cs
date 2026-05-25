using LanguageSchool.Application.Features.ExamRegistrations.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Application.Features.ExamRegistrations.Commands;

public sealed record CreateExamRegistrationCommand(CreateExamRegistrationDto Dto) : IRequest<int>;

public sealed class CreateExamRegistrationCommandValidator : AbstractValidator<CreateExamRegistrationCommand>
{
    public CreateExamRegistrationCommandValidator()
    {
        RuleFor(x => x.Dto.StudentId)
            .GreaterThan(0).WithMessage("Student ID must be greater than 0");

        RuleFor(x => x.Dto.ExamId)
            .GreaterThan(0).WithMessage("Exam ID must be greater than 0");

        RuleFor(x => x.Dto.RegistrationDate)
            .NotEmpty().WithMessage("Registration date is required");
    }
}

public sealed class CreateExamRegistrationCommandHandler : IRequestHandler<CreateExamRegistrationCommand, int>
{
    private readonly IAppDbContext _context;
    private readonly IAppCurrentUser _currentUser;

    public CreateExamRegistrationCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<int> Handle(CreateExamRegistrationCommand request, CancellationToken ct)
    {
        var studentId = _currentUser.IsAdmin
            ? request.Dto.StudentId
            : (_currentUser.UserId ?? throw new LanguageSchoolBusinessRuleException("unauthorized", "Unauthorized"));

        // Verify Exam exists
        var examExists = await _context.Exams
            .AnyAsync(e => e.Id == request.Dto.ExamId && !e.IsDeleted, ct);

        if (!examExists)
            throw new NotFoundException(nameof(ExamEntity), request.Dto.ExamId);

        var studentExists = await _context.Users
            .AnyAsync(u => u.Id == studentId && !u.IsDeleted, ct);
        if (!studentExists)
            throw new NotFoundException("User", studentId);

        // Business Logic: Check if student is already registered for this exam
        var alreadyRegistered = await _context.ExamRegistrations
            .AnyAsync(r => r.StudentId == studentId
                        && r.ExamId == request.Dto.ExamId
                        && !r.IsDeleted, ct);

        if (alreadyRegistered)
            throw new LanguageSchoolConflictException("Student is already registered for this exam");

        var registration = new ExamRegistrationEntity
        {
            StudentId = studentId,
            ExamId = request.Dto.ExamId,
            RegistrationDate = request.Dto.RegistrationDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.ExamRegistrations.Add(registration);
        await _context.SaveChangesAsync(ct);

        return registration.Id;
    }
}
