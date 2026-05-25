namespace LanguageSchool.Application.Features.Exams.DTOs;

public sealed record ExamDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime ExamDate { get; init; }
    public int CourseId { get; init; }
    public string? CourseName { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
