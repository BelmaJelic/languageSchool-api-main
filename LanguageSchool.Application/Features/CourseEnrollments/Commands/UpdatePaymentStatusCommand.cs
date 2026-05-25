namespace LanguageSchool.Application.Features.CourseEnrollments.Commands;

public sealed record UpdatePaymentStatusCommand(int EnrollmentId, bool IsPaid) : IRequest;

public sealed class UpdatePaymentStatusCommandHandler : IRequestHandler<UpdatePaymentStatusCommand>
{
    private readonly IAppDbContext _context;

    public UpdatePaymentStatusCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdatePaymentStatusCommand request, CancellationToken ct)
    {
        var enrollment = await _context.CourseEnrollments
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId && !e.IsDeleted, ct);

        if (enrollment is null)
            throw new NotFoundException($"Enrollment with ID {request.EnrollmentId} not found.");

        enrollment.IsPaid = request.IsPaid;
        enrollment.PaymentDate = request.IsPaid ? DateTime.UtcNow : null;
        enrollment.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class UpdatePaymentStatusCommandValidator : AbstractValidator<UpdatePaymentStatusCommand>
{
    public UpdatePaymentStatusCommandValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .GreaterThan(0)
            .WithMessage("EnrollmentId must be greater than 0.");
    }
}
