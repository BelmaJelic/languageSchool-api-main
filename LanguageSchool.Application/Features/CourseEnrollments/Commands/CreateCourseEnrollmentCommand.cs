using LanguageSchool.Application.Abstractions;
using LanguageSchool.Application.Features.CourseEnrollments.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseEnrollments.Commands;

public sealed record CreateCourseEnrollmentCommand(CreateCourseEnrollmentDto Dto) : IRequest<int>;

public sealed class CreateCourseEnrollmentCommandValidator : AbstractValidator<CreateCourseEnrollmentCommand>
{
    public CreateCourseEnrollmentCommandValidator()
    {
        RuleFor(x => x.Dto.StudentId)
            .GreaterThan(0).WithMessage("Student ID must be greater than 0");

        RuleFor(x => x.Dto.CourseId)
            .GreaterThan(0).WithMessage("Course ID must be greater than 0");

        RuleFor(x => x.Dto.EnrollmentDate)
            .NotEmpty().WithMessage("Enrollment date is required");
    }
}

public sealed class CreateCourseEnrollmentCommandHandler : IRequestHandler<CreateCourseEnrollmentCommand, int>
{
    private readonly IAppDbContext _context;
    private readonly IAppCurrentUser _currentUser;

    public CreateCourseEnrollmentCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<int> Handle(CreateCourseEnrollmentCommand request, CancellationToken ct)
    {
        // IDOR protection: force StudentId from JWT unless caller is Admin
        var studentId = _currentUser.IsAdmin
            ? request.Dto.StudentId
            : (_currentUser.UserId ?? throw new LanguageSchoolBusinessRuleException("unauthorized", "Unauthorized"));

        // Verify Course exists
        var courseExists = await _context.Courses
            .AnyAsync(c => c.Id == request.Dto.CourseId && !c.IsDeleted, ct);

        if (!courseExists)
            throw new NotFoundException(nameof(CourseEntity), request.Dto.CourseId);

        // Verify Student exists
        var studentExists = await _context.Users
            .AnyAsync(u => u.Id == studentId && !u.IsDeleted, ct);
        if (!studentExists)
            throw new NotFoundException("User", studentId);

        // Business Logic: Check if student is already enrolled in this course
        var alreadyEnrolled = await _context.CourseEnrollments
            .AnyAsync(e => e.StudentId == studentId
                        && e.CourseId == request.Dto.CourseId
                        && !e.IsDeleted, ct);

        if (alreadyEnrolled)
            throw new LanguageSchoolConflictException("Student is already enrolled in this course");

        var enrollment = new CourseEnrollmentEntity
        {
            StudentId = studentId,
            CourseId = request.Dto.CourseId,
            EnrollmentDate = request.Dto.EnrollmentDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.CourseEnrollments.Add(enrollment);
        await _context.SaveChangesAsync(ct);

        return enrollment.Id;
    }
}
