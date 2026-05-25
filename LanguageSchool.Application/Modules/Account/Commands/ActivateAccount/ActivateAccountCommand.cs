namespace LanguageSchool.Application.Modules.Account.Commands.ActivateAccount;

public sealed record ActivateAccountCommand(string Token) : IRequest<bool>;

public sealed class ActivateAccountCommandValidator : AbstractValidator<ActivateAccountCommand>
{
    public ActivateAccountCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Activation token is required.");
    }
}

public sealed class ActivateAccountCommandHandler(IAppDbContext ctx)
    : IRequestHandler<ActivateAccountCommand, bool>
{
    public async Task<bool> Handle(ActivateAccountCommand request, CancellationToken ct)
    {
        var user = await ctx.Users
            .FirstOrDefaultAsync(u =>
                u.EmailVerificationToken == request.Token &&
                !u.IsDeleted, ct);

        if (user is null)
            throw new LanguageSchoolNotFoundException("Nevažeći aktivacioni token.");

        if (user.EmailVerificationTokenExpiry < DateTime.UtcNow)
            throw new LanguageSchoolConflictException("Aktivacioni token je istekao. Zatražite novi.");

        if (user.IsEmailVerified)
            throw new LanguageSchoolConflictException("Email je već verificiran.");

        user.IsEmailVerified = true;
        user.IsEnabled = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiry = null;

        await ctx.SaveChangesAsync(ct);

        return true;
    }
}
