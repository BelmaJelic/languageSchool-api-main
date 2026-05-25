using LanguageSchool.Application.Features.Countries.Commands;
using LanguageSchool.Application.Features.Countries.DTOs;
using LanguageSchool.Application.Features.Countries.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class CountriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CountriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCountriesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CountryDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCountryByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateCountryDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateCountryCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCountryDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateCountryCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCountryCommand(id), ct);
        return NoContent();
    }
}
