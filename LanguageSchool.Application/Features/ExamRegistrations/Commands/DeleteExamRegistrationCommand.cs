using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Exams;

namespace LanguageSchool.Application.Features.ExamRegistrations.Commands;

public sealed record DeleteExamRegistrationCommand(int Id) : IRequest;

public sealed class DeleteExamRegistrationCommandHandler : IRequestHandler<DeleteExamRegistrationCommand>
{
    private readonly IAppDbContext _context;

    public DeleteExamRegistrationCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteExamRegistrationCommand request, CancellationToken ct)
    {
        var registration = await _context.ExamRegistrations
            .FirstOrDefaultAsync(r => r.Id == request.Id && !r.IsDeleted, ct);

        if (registration == null)
            throw new NotFoundException(nameof(ExamRegistrationEntity), request.Id);

        registration.IsDeleted = true;
        registration.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
