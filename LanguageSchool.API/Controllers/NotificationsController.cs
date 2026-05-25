using LanguageSchool.Application.Features.Notifications.Commands;
using LanguageSchool.Application.Features.Notifications.DTOs;
using LanguageSchool.Application.Features.Notifications.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<NotificationDto>>> GetAll(
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDirection = null,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetAllNotificationsQuery(orderBy, orderDirection), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NotificationDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetNotificationByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create([FromBody] CreateNotificationDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateNotificationCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateNotificationDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        await _mediator.Send(new UpdateNotificationCommand(dto), ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteNotificationCommand(id), ct);
        return NoContent();
    }
}
