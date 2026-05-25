using FluentAssertions;
using FluentValidation.TestHelper;
using LanguageSchool.Application.Features.CourseEnrollments.Commands;
using LanguageSchool.Application.Features.CourseEnrollments.DTOs;

namespace LanguageSchool.Tests.Enrollments;

public class CreateEnrollmentValidatorTests
{
    private readonly CreateCourseEnrollmentCommandValidator _validator;

    public CreateEnrollmentValidatorTests()
    {
        _validator = new CreateCourseEnrollmentCommandValidator();
    }

    [Fact]
    public void Validate_ValidEnrollment_ShouldPass()
    {
        // Arrange
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 1,
            CourseId = 1,
            EnrollmentDate = DateTime.UtcNow
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidStudentId_ShouldFail(int studentId)
    {
        // Arrange
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = studentId,
            CourseId = 1,
            EnrollmentDate = DateTime.UtcNow
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.StudentId)
            .WithErrorMessage("Student ID must be greater than 0");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Validate_InvalidCourseId_ShouldFail(int courseId)
    {
        // Arrange
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 1,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.CourseId)
            .WithErrorMessage("Course ID must be greater than 0");
    }

    [Fact]
    public void Validate_DefaultEnrollmentDate_ShouldFail()
    {
        // Arrange
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 1,
            CourseId = 1,
            EnrollmentDate = default
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.EnrollmentDate)
            .WithErrorMessage("Enrollment date is required");
    }

    [Fact]
    public void Validate_MultipleInvalidFields_ShouldFailAll()
    {
        // Arrange
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 0,
            CourseId = -1,
            EnrollmentDate = default
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Dto.StudentId);
        result.ShouldHaveValidationErrorFor(x => x.Dto.CourseId);
        result.ShouldHaveValidationErrorFor(x => x.Dto.EnrollmentDate);
        result.Errors.Count.Should().Be(3);
    }

    [Fact]
    public void Validate_FutureEnrollmentDate_ShouldPass()
    {
        // Arrange - Enrollment date in the future is allowed
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 1,
            CourseId = 1,
            EnrollmentDate = DateTime.UtcNow.AddDays(30)
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_PastEnrollmentDate_ShouldPass()
    {
        // Arrange - Past enrollment date is allowed (backdating)
        var command = new CreateCourseEnrollmentCommand(new CreateCourseEnrollmentDto
        {
            StudentId = 1,
            CourseId = 1,
            EnrollmentDate = DateTime.UtcNow.AddDays(-30)
        });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
