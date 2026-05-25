using LanguageSchool.Application.Abstractions;
using LanguageSchool.Application.Features.CourseEnrollments.Commands;
using LanguageSchool.Application.Features.CourseEnrollments.DTOs;
using LanguageSchool.Application.Features.CourseEnrollments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CourseEnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppCurrentUser _currentUser;

    public CourseEnrollmentsController(IMediator mediator, IAppCurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("by-student/{studentId}")]
    public async Task<ActionResult<List<CourseEnrollmentDto>>> GetByStudent(int studentId, CancellationToken ct)
    {
        if (!_currentUser.IsAdmin && _currentUser.UserId != studentId)
            return Forbid();

        var result = await _mediator.Send(new GetEnrollmentsByStudentQuery(studentId), ct);
        return Ok(result);
    }

    [HttpGet("by-course/{courseId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<CourseEnrollmentDto>>> GetByCourse(int courseId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetEnrollmentsByCourseQuery(courseId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateCourseEnrollmentDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateCourseEnrollmentCommand(dto), ct);
        return Ok(id);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCourseEnrollmentCommand(id), ct);
        return NoContent();
    }

    [HttpPatch("{id}/payment-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdatePaymentStatus(int id, [FromBody] UpdatePaymentStatusDto dto, CancellationToken ct)
    {
        await _mediator.Send(new UpdatePaymentStatusCommand(id, dto.IsPaid), ct);
        return NoContent();
    }

    [HttpGet("{id}/certificate")]
    public async Task<IActionResult> GetCertificate(int id, CancellationToken ct)
    {
        var pdfBytes = await _mediator.Send(new GetEnrollmentCertificateQuery(id, _currentUser.UserId, _currentUser.IsAdmin), ct);
        return File(pdfBytes, "application/pdf", $"potvrda-upis-{id}.pdf");
    }
}

public record UpdatePaymentStatusDto(bool IsPaid);
