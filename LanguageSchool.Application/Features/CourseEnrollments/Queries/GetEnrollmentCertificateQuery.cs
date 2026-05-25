namespace LanguageSchool.Application.Features.CourseEnrollments.Queries;

public sealed record GetEnrollmentCertificateQuery(int EnrollmentId, int? CurrentUserId = null, bool IsAdmin = false) : IRequest<byte[]>;

public sealed class GetEnrollmentCertificateQueryHandler : IRequestHandler<GetEnrollmentCertificateQuery, byte[]>
{
    private readonly IAppDbContext _context;
    private readonly IPdfService _pdfService;

    public GetEnrollmentCertificateQueryHandler(IAppDbContext context, IPdfService pdfService)
    {
        _context = context;
        _pdfService = pdfService;
    }

    public async Task<byte[]> Handle(GetEnrollmentCertificateQuery request, CancellationToken ct)
    {
        var enrollment = await _context.CourseEnrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Where(e => e.Id == request.EnrollmentId && !e.IsDeleted)
            .FirstOrDefaultAsync(ct);

        if (enrollment is null)
            throw new NotFoundException($"Enrollment with ID {request.EnrollmentId} not found.");

        // Ownership check (IDOR protection)
        if (!request.IsAdmin && enrollment.StudentId != request.CurrentUserId)
            throw new LanguageSchoolBusinessRuleException("certificate.forbidden", "You may only download your own certificate.");

        // Certificate is only issued for completed and paid enrollments
        var isCompleted = enrollment.Course.CourseDate <= DateTime.UtcNow;
        if (!isCompleted)
            throw new LanguageSchoolBusinessRuleException("certificate.not_completed", "Certificate is available only after the course is completed.");
        if (!enrollment.IsPaid)
            throw new LanguageSchoolBusinessRuleException("certificate.not_paid", "Certificate is available only after payment is confirmed.");

        var certificateData = new EnrollmentCertificateData(
            StudentName: $"{enrollment.Student.Firstname} {enrollment.Student.Lastname}",
            StudentEmail: enrollment.Student.Email,
            CourseName: enrollment.Course.Name,
            CourseDate: enrollment.Course.CourseDate,
            EnrollmentDate: enrollment.EnrollmentDate,
            IsPaid: enrollment.IsPaid,
            ProfessorName: enrollment.Course.ProfessorName,
            DurationInHours: enrollment.Course.DurationInHours,
            CertificateNumber: $"CERT-{enrollment.Id:D6}-{DateTime.UtcNow:yyyyMMdd}"
        );

        return _pdfService.GenerateEnrollmentCertificate(certificateData);
    }
}

public sealed class GetEnrollmentCertificateQueryValidator : AbstractValidator<GetEnrollmentCertificateQuery>
{
    public GetEnrollmentCertificateQueryValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .GreaterThan(0)
            .WithMessage("Enrollment ID must be greater than 0.");
    }
}
