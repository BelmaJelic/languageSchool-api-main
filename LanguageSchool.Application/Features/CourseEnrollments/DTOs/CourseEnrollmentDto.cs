namespace LanguageSchool.Application.Features.CourseEnrollments.DTOs;

public sealed record CourseEnrollmentDto
{
    public int Id { get; init; }
    public DateTime EnrollmentDate { get; init; }
    public bool IsPaid { get; init; }
    public DateTime? PaymentDate { get; init; }
    public int StudentId { get; init; }
    public string? StudentName { get; init; }
    public string? StudentEmail { get; init; }
    public int CourseId { get; init; }
    public string? CourseName { get; init; }
    public DateTime? CourseDate { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
