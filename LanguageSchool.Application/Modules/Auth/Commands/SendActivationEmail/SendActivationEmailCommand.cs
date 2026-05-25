namespace LanguageSchool.Application.Modules.Auth.Commands.SendActivationEmail;

public sealed record SendActivationEmailCommand(string Email) : IRequest<bool>;

public sealed class SendActivationEmailCommandValidator : AbstractValidator<SendActivationEmailCommand>
{
    public SendActivationEmailCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}

public sealed class SendActivationEmailCommandHandler(
    IAppDbContext ctx,
    IEmailService emailService)
    : IRequestHandler<SendActivationEmailCommand, bool>
{
    public async Task<bool> Handle(SendActivationEmailCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await ctx.Users
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email && !x.IsDeleted, ct);

        if (user is null)
        {
            // Don't reveal if email exists - return true anyway
            return true;
        }

        if (user.IsEmailVerified)
        {
            // Already verified
            return true;
        }

        // Generate token
        var token = Guid.NewGuid().ToString("N");
        user.EmailVerificationToken = token;
        user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24);

        await ctx.SaveChangesAsync(ct);

        // Send email
        await emailService.SendActivationEmailAsync(user.Email, token, ct);

        return true;
    }
}
