using LanguageSchool.Application.Common;
using LanguageSchool.Application.Features.Courses.Commands;
using LanguageSchool.Application.Features.Courses.DTOs;
using LanguageSchool.Application.Features.Courses.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CoursesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseDto>>> GetAll(
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDirection = null,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetAllCoursesQuery(orderBy, orderDirection), ct);
        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PageResult<CourseDto>>> GetAllPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDirection = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? searchTerm = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        CancellationToken ct = default)
    {
        var query = new GetAllCoursesPagedQuery
        {
            Paging = new PageRequest { Page = page, PageSize = pageSize },
            OrderBy = orderBy,
            OrderDirection = orderDirection,
            CategoryId = categoryId,
            SearchTerm = searchTerm,
            MinPrice = minPrice,
            MaxPrice = maxPrice
        };
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<CourseSearchResultDto>>> Search(
        [FromQuery] string? q,
        [FromQuery] int maxResults = 10,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new SearchCoursesQuery(q, maxResults), ct);
        return Ok(result);
    }

    [HttpGet("by-category/{categoryId}")]
    public async Task<ActionResult<List<CourseDto>>> GetByCategory(int categoryId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCoursesByCategoryQuery(categoryId), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCourseByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateCourseDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateCourseCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCourseDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateCourseCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCourseCommand(id), ct);
        return NoContent();
    }

    [HttpGet("report/pdf")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetCourseListReport(
        [FromQuery] int? categoryId = null,
        CancellationToken ct = default)
    {
        var pdfBytes = await _mediator.Send(new GetCourseListReportQuery(categoryId), ct);
        var fileName = categoryId.HasValue
            ? $"kursevi-kategorija-{categoryId}-{DateTime.UtcNow:yyyyMMdd}.pdf"
            : $"kursevi-lista-{DateTime.UtcNow:yyyyMMdd}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }
}
