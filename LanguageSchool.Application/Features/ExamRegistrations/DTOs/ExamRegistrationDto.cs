namespace LanguageSchool.Application.Features.ExamRegistrations.DTOs;

public sealed record ExamRegistrationDto
{
    public int Id { get; init; }
    public DateTime RegistrationDate { get; init; }
    public int StudentId { get; init; }
    public int ExamId { get; init; }
    public string? ExamName { get; init; }
    public DateTime? ExamDate { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ModifiedAtUtc { get; init; }
}
