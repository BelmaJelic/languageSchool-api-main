namespace LanguageSchool.Application.Features.CourseEnrollments.DTOs;

public sealed record CreateCourseEnrollmentDto
{
    public int StudentId { get; init; }
    public int CourseId { get; init; }
    public DateTime EnrollmentDate { get; init; }
}
