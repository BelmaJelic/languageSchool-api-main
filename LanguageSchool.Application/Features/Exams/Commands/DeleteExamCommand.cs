using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Application.Features.Exams.Commands;

public sealed record DeleteExamCommand(int Id) : IRequest;

public sealed class DeleteExamCommandHandler : IRequestHandler<DeleteExamCommand>
{
    private readonly IAppDbContext _context;

    public DeleteExamCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteExamCommand request, CancellationToken ct)
    {
        var exam = await _context.Exams
            .FirstOrDefaultAsync(e => e.Id == request.Id && !e.IsDeleted, ct);

        if (exam == null)
            throw new NotFoundException(nameof(ExamEntity), request.Id);

        exam.IsDeleted = true;
        exam.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
