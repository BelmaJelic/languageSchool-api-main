using LanguageSchool.Application.Features.ExamRegistrations.DTOs;

namespace LanguageSchool.Application.Features.ExamRegistrations.Queries;

public sealed record GetRegistrationsByStudentQuery(int StudentId) : IRequest<List<ExamRegistrationDto>>;

public sealed class GetRegistrationsByStudentQueryHandler : IRequestHandler<GetRegistrationsByStudentQuery, List<ExamRegistrationDto>>
{
    private readonly IAppDbContext _context;

    public GetRegistrationsByStudentQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExamRegistrationDto>> Handle(GetRegistrationsByStudentQuery request, CancellationToken ct)
    {
        return await _context.ExamRegistrations
            .Where(r => r.StudentId == request.StudentId && !r.IsDeleted)
            .OrderByDescending(r => r.RegistrationDate)
            .Select(r => new ExamRegistrationDto
            {
                Id = r.Id,
                RegistrationDate = r.RegistrationDate,
                StudentId = r.StudentId,
                ExamId = r.ExamId,
                ExamName = r.Exam.Name,
                ExamDate = r.Exam.ExamDate,
                CreatedAtUtc = r.CreatedAtUtc,
                ModifiedAtUtc = r.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
