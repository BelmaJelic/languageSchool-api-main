using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.CourseEnrollments.Commands;

public sealed record DeleteCourseEnrollmentCommand(int Id) : IRequest;

public sealed class DeleteCourseEnrollmentCommandHandler : IRequestHandler<DeleteCourseEnrollmentCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCourseEnrollmentCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCourseEnrollmentCommand request, CancellationToken ct)
    {
        var enrollment = await _context.CourseEnrollments
            .FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDeleted, ct);

        if (enrollment == null)
            throw new NotFoundException(nameof(CourseEnrollmentEntity), request.Id);

        enrollment.IsDeleted = true;
        enrollment.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
