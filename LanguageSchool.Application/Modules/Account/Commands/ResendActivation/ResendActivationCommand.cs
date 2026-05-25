using LanguageSchool.Application.Abstractions;

namespace LanguageSchool.Application.Modules.Account.Commands.ResendActivation;

public sealed record ResendActivationCommand(string Email) : IRequest<bool>;

public sealed class ResendActivationCommandValidator : AbstractValidator<ResendActivationCommand>
{
    public ResendActivationCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}

public sealed class ResendActivationCommandHandler(IAppDbContext ctx, IEmailService emailService)
    : IRequestHandler<ResendActivationCommand, bool>
{
    public async Task<bool> Handle(ResendActivationCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await ctx.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email && !u.IsDeleted, ct);

        // Always return success to prevent email enumeration
        if (user is null)
            return true;

        // Maintain anti-enumeration: silently no-op if account already verified
        if (user.IsEmailVerified)
            return true;

        // Generate new activation token
        var activationToken = Guid.NewGuid().ToString("N");
        user.EmailVerificationToken = activationToken;
        user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24);

        await ctx.SaveChangesAsync(ct);

        // Send email
        await emailService.SendActivationEmailAsync(user.Email, activationToken, ct);

        return true;
    }
}
