namespace LanguageSchool.Application.Features.Exams.DTOs;

public sealed record CreateExamDto
{
    public string Name { get; init; } = string.Empty;
    public DateTime ExamDate { get; init; }
    public int CourseId { get; init; }
}
