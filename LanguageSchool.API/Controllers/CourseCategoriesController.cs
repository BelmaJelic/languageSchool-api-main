using LanguageSchool.Application.Features.CourseCategories.Commands;
using LanguageSchool.Application.Features.CourseCategories.DTOs;
using LanguageSchool.Application.Features.CourseCategories.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class CourseCategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CourseCategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseCategoryDto>>> GetAll(
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDirection = null,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetAllCourseCategoriesQuery(orderBy, orderDirection), ct);
        return Ok(result);
    }

    [HttpGet("enabled")]
    public async Task<ActionResult<List<CourseCategoryDto>>> GetEnabled(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetEnabledCourseCategoriesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseCategoryDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCourseCategoryByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateCourseCategoryDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateCourseCategoryCommand(dto.Name, dto.Description), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCourseCategoryDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateCourseCategoryCommand(dto.Id, dto.Name, dto.Description), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCourseCategoryCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id}/toggle-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        await _mediator.Send(new ToggleCategoryStatusCommand(id), ct);
        return NoContent();
    }
}
