namespace LanguageSchool.Application.Features.CourseCategories.DTOs;

public sealed record CreateCourseCategoryDto
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
}
