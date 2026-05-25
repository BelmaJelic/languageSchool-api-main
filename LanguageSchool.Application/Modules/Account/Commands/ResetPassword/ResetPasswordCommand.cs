using Microsoft.AspNetCore.Identity;

namespace LanguageSchool.Application.Modules.Account.Commands.ResetPassword;

public sealed record ResetPasswordCommand(string Token, string NewPassword) : IRequest<bool>;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Reset token is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");
    }
}

public sealed class ResetPasswordCommandHandler(
    IAppDbContext ctx,
    IPasswordHasher<LanguageSchoolUserEntity> hasher)
    : IRequestHandler<ResetPasswordCommand, bool>
{
    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(u =>
                u.PasswordResetToken == request.Token &&
                !u.IsDeleted, ct);

        if (user is null)
            throw new LanguageSchoolNotFoundException("Nevažeći reset token.");

        if (user.PasswordResetTokenExpiry < DateTime.UtcNow)
            throw new LanguageSchoolConflictException("Reset token je istekao. Zatražite novi.");

        // Update password
        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.TokenVersion++; // Invalidate all existing tokens

        await ctx.SaveChangesAsync(ct);

        return true;
    }
}
