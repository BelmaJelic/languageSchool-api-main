using LanguageSchool.Application.Abstractions;
using LanguageSchool.Application.Features.Users.Commands;
using LanguageSchool.Application.Features.Users.DTOs;
using LanguageSchool.Application.Features.Users.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppCurrentUser _currentUser;

    public UsersController(IMediator mediator, IAppCurrentUser currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
    {
        if (!_currentUser.IsAdmin && _currentUser.UserId != id)
            return Forbid();

        var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
            return BadRequest("ID mismatch");

        if (!_currentUser.IsAdmin && _currentUser.UserId != id)
            return Forbid();

        await _mediator.Send(new UpdateUserCommand(dto), ct);
        return NoContent();
    }

    [HttpPost("{id}/profile-image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<ProfileImageUploadResponse>> UploadProfileImage(
        int id,
        IFormFile file,
        CancellationToken ct)
    {
        if (!_currentUser.IsAdmin && _currentUser.UserId != id)
            return Forbid();

        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("File exceeds maximum size of 5 MB.");

        using var stream = file.OpenReadStream();
        var imageUrl = await _mediator.Send(new UploadProfileImageCommand(
            id,
            stream,
            file.FileName,
            file.ContentType), ct);

        return Ok(new ProfileImageUploadResponse(imageUrl));
    }
}

public record ProfileImageUploadResponse(string ImageUrl);
