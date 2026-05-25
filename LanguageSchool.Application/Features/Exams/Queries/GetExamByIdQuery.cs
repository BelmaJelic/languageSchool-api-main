using LanguageSchool.Application.Features.Exams.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Application.Features.Exams.Queries;

public sealed record GetExamByIdQuery(int Id) : IRequest<ExamDto>;

public sealed class GetExamByIdQueryHandler : IRequestHandler<GetExamByIdQuery, ExamDto>
{
    private readonly IAppDbContext _context;

    public GetExamByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ExamDto> Handle(GetExamByIdQuery request, CancellationToken ct)
    {
        var exam = await _context.Exams
            .Where(e => e.Id == request.Id && !e.IsDeleted)
            .Select(e => new ExamDto
            {
                Id = e.Id,
                Name = e.Name,
                ExamDate = e.ExamDate,
                CourseId = e.CourseId,
                CourseName = null,
                CreatedAtUtc = e.CreatedAtUtc,
                ModifiedAtUtc = e.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (exam is null)
            throw new NotFoundException(nameof(ExamEntity), request.Id);

        return exam;
    }
}
