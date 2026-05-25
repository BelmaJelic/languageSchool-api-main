using LanguageSchool.Application.Abstractions;

namespace LanguageSchool.Application.Modules.Account.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest<bool>;

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}

public sealed class ForgotPasswordCommandHandler(IAppDbContext ctx, IEmailService emailService)
    : IRequestHandler<ForgotPasswordCommand, bool>
{
    public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await ctx.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email && !u.IsDeleted, ct);

        // Always return success to prevent email enumeration
        if (user is null)
            return true;

        // Generate reset token
        var resetToken = Guid.NewGuid().ToString("N");
        user.PasswordResetToken = resetToken;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

        await ctx.SaveChangesAsync(ct);

        // Send email
        await emailService.SendPasswordResetEmailAsync(user.Email, resetToken, ct);

        return true;
    }
}
