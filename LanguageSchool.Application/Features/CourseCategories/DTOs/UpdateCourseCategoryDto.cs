namespace LanguageSchool.Application.Features.CourseCategories.DTOs;

public sealed record UpdateCourseCategoryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
