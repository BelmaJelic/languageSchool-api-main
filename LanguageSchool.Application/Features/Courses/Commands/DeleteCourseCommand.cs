using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Application.Features.Courses.Commands;

public sealed record DeleteCourseCommand(int Id) : IRequest;

public sealed class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCourseCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCourseCommand request, CancellationToken ct)
    {
        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (course == null)
            throw new NotFoundException(nameof(CourseEntity), request.Id);

        course.IsDeleted = true;
        course.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
