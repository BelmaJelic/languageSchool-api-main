using LanguageSchool.Application.Modules.Account.Commands.ActivateAccount;
using LanguageSchool.Application.Modules.Account.Commands.ForgotPassword;
using LanguageSchool.Application.Modules.Account.Commands.ResendActivation;
using LanguageSchool.Application.Modules.Account.Commands.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSchool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AccountController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Activate account using email verification token
    /// </summary>
    [HttpGet("activate")]
    [AllowAnonymous]
    public async Task<ActionResult> ActivateAccount([FromQuery] string token, CancellationToken ct)
    {
        await mediator.Send(new ActivateAccountCommand(token), ct);
        return Ok(new { message = "Nalog je uspješno aktiviran." });
    }

    /// <summary>
    /// Request password reset email
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(new { message = "Ako nalog postoji, email za reset lozinke je poslan." });
    }

    /// <summary>
    /// Reset password using token
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(new { message = "Lozinka je uspješno promijenjena." });
    }

    /// <summary>
    /// Resend activation email
    /// </summary>
    [HttpPost("resend-activation")]
    [AllowAnonymous]
    public async Task<ActionResult> ResendActivation([FromBody] ResendActivationCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok(new { message = "Ako nalog postoji i nije aktiviran, aktivacioni email je poslan." });
    }
}
