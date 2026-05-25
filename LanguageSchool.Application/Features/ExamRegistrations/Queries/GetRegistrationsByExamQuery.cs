using LanguageSchool.Application.Features.ExamRegistrations.DTOs;

namespace LanguageSchool.Application.Features.ExamRegistrations.Queries;

public sealed record GetRegistrationsByExamQuery(int ExamId) : IRequest<List<ExamRegistrationDto>>;

public sealed class GetRegistrationsByExamQueryHandler : IRequestHandler<GetRegistrationsByExamQuery, List<ExamRegistrationDto>>
{
    private readonly IAppDbContext _context;

    public GetRegistrationsByExamQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExamRegistrationDto>> Handle(GetRegistrationsByExamQuery request, CancellationToken ct)
    {
        return await _context.ExamRegistrations
            .Where(r => r.ExamId == request.ExamId && !r.IsDeleted)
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
