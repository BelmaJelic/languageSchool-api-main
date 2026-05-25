using LanguageSchool.Application.Features.CourseEnrollments.DTOs;

namespace LanguageSchool.Application.Features.CourseEnrollments.Queries;

public sealed record GetEnrollmentsByStudentQuery(int StudentId) : IRequest<List<CourseEnrollmentDto>>;

public sealed class GetEnrollmentsByStudentQueryHandler : IRequestHandler<GetEnrollmentsByStudentQuery, List<CourseEnrollmentDto>>
{
    private readonly IAppDbContext _context;

    public GetEnrollmentsByStudentQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseEnrollmentDto>> Handle(GetEnrollmentsByStudentQuery request, CancellationToken ct)
    {
        return await _context.CourseEnrollments
            .Where(e => e.StudentId == request.StudentId && !e.IsDeleted)
            .OrderByDescending(e => e.EnrollmentDate)
            .Select(e => new CourseEnrollmentDto
            {
                Id = e.Id,
                EnrollmentDate = e.EnrollmentDate,
                IsPaid = e.IsPaid,
                PaymentDate = e.PaymentDate,
                StudentId = e.StudentId,
                StudentName = e.Student.Firstname + " " + e.Student.Lastname,
                StudentEmail = e.Student.Email,
                CourseId = e.CourseId,
                CourseName = e.Course.Name,
                CourseDate = e.Course.CourseDate,
                CreatedAtUtc = e.CreatedAtUtc,
                ModifiedAtUtc = e.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
