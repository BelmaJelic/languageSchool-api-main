namespace LanguageSchool.Application.Features.Courses.DTOs;

public sealed record UpdateCourseDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int? MaxStudents { get; init; }
    public decimal? Price { get; init; }
    public DateTime CourseDate { get; init; }
    public string? CourseType { get; init; }
    public int? NumberOfClasses { get; init; }
    public int? DurationInHours { get; init; }
    public string? ProfessorName { get; init; }
    public int? CategoryId { get; init; }
    public int? ProfessorId { get; init; }
}
