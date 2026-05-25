namespace LanguageSchool.Application.Features.ExamRegistrations.DTOs;

public sealed record CreateExamRegistrationDto
{
    public int StudentId { get; init; }
    public int ExamId { get; init; }
    public DateTime RegistrationDate { get; init; }
}
