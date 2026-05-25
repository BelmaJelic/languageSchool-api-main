using LanguageSchool.Application.Abstractions;
using LanguageSchool.Application.Features.ExamRegistrations.Commands;
using LanguageSchool.Application.Features.ExamRegistrations.DTOs;
using LanguageSchool.Application.Features.ExamRegistrations.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExamRegistrationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppCurrentUser _currentUser;

    public ExamRegistrationsController(IMediator mediator, IAppCurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("by-student/{studentId}")]
    public async Task<ActionResult<List<ExamRegistrationDto>>> GetByStudent(int studentId, CancellationToken ct)
    {
        if (!_currentUser.IsAdmin && _currentUser.UserId != studentId)
            return Forbid();

        var result = await _mediator.Send(new GetRegistrationsByStudentQuery(studentId), ct);
        return Ok(result);
    }

    [HttpGet("by-exam/{examId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ExamRegistrationDto>>> GetByExam(int examId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetRegistrationsByExamQuery(examId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateExamRegistrationDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateExamRegistrationCommand(dto), ct);
        return Ok(id);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteExamRegistrationCommand(id), ct);
        return NoContent();
    }
}
