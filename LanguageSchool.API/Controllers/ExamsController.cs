using LanguageSchool.Application.Features.Exams.Commands;
using LanguageSchool.Application.Features.Exams.DTOs;
using LanguageSchool.Application.Features.Exams.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class ExamsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExamsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExamDto>>> GetAll(
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDirection = null,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetAllExamsQuery(orderBy, orderDirection), ct);
        return Ok(result);
    }

    [HttpGet("by-course/{courseId}")]
    public async Task<ActionResult<List<ExamDto>>> GetByCourse(int courseId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetExamsByCourseQuery(courseId), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExamDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetExamByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateExamDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateExamCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateExamDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateExamCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteExamCommand(id), ct);
        return NoContent();
    }
}
