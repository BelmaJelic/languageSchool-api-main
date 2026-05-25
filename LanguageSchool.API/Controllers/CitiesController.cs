using LanguageSchool.Application.Features.Cities.Commands;
using LanguageSchool.Application.Features.Cities.DTOs;
using LanguageSchool.Application.Features.Cities.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class CitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CitiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CityDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCitiesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("by-country/{countryId}")]
    public async Task<ActionResult<List<CityDto>>> GetByCountry(int countryId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCitiesByCountryIdQuery(countryId), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CityDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCityByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateCityDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateCityCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateCityDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateCityCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteCityCommand(id), ct);
        return NoContent();
    }
}
