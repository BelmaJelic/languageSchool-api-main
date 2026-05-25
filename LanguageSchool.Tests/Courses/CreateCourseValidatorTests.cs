using FluentAssertions;
using FluentValidation.TestHelper;
using LanguageSchool.Application.Features.Courses.Commands;
using LanguageSchool.Application.Features.Courses.DTOs;
using LanguageSchool.Domain.Entities.Courses;

namespace LanguageSchool.Tests.Courses;

public class CreateCourseValidatorTests
{
    private readonly CreateCourseCommandValidator _validator;

    public CreateCourseValidatorTests()
    {
        _validator = new CreateCourseCommandValidator();
    }

    [Fact]
    public void Validate_ValidCourse_ShouldPass()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Engleski jezik A1",
            CourseDate = DateTime.UtcNow.AddDays(30),
            CourseType = "A1",
            NumberOfClasses = 20,
            DurationInHours = 40
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyName_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "",
            CourseDate = DateTime.UtcNow.AddDays(30)
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.Name);
    }

    [Fact]
    public void Validate_NameTooShort_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "AB",  // Less than minimum 3 characters
            CourseDate = DateTime.UtcNow.AddDays(30)
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.Name);
    }

    [Fact]
    public void Validate_NameTooLong_ShouldFail()
    {
        // Arrange
        var longName = new string('A', CourseEntity.Constraints.NameMaxLength + 1);
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = longName,
            CourseDate = DateTime.UtcNow.AddDays(30)
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.Name);
    }

    [Fact]
    public void Validate_DefaultCourseDate_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Valid Course Name",
            CourseDate = default
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.CourseDate);
    }

    [Fact]
    public void Validate_NegativeNumberOfClasses_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Valid Course",
            CourseDate = DateTime.UtcNow.AddDays(30),
            NumberOfClasses = -5
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.NumberOfClasses);
    }

    [Fact]
    public void Validate_ZeroDurationInHours_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Valid Course",
            CourseDate = DateTime.UtcNow.AddDays(30),
            DurationInHours = 0
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.DurationInHours);
    }

    [Fact]
    public void Validate_NegativeCategoryId_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Valid Course",
            CourseDate = DateTime.UtcNow.AddDays(30),
            CategoryId = -1
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.CategoryId);
    }

    [Fact]
    public void Validate_NullOptionalFields_ShouldPass()
    {
        // Arrange
        var command = new CreateCourseCommand(new CreateCourseDto
        {
            Name = "Valid Course",
            CourseDate = DateTime.UtcNow.AddDays(30),
            CourseType = null,
            ProfessorName = null,
            NumberOfClasses = null,
            DurationInHours = null,
            CategoryId = null
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
