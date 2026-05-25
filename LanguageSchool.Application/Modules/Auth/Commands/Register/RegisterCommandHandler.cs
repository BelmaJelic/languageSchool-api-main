using LanguageSchool.Application.Abstractions;
using LanguageSchool.Application.Modules.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    IPasswordHasher<LanguageSchoolUserEntity> hasher,
    IEmailService emailService,
    IRecaptchaService recaptcha)
    : IRequestHandler<RegisterCommand, RegisterCommandDto>
{
    public async Task<RegisterCommandDto> Handle(RegisterCommand request, CancellationToken ct)
    {
        // Validate reCAPTCHA
        var isValidRecaptcha = await recaptcha.ValidateTokenAsync(request.RecaptchaToken, ct);
        if (!isValidRecaptcha)
            throw new LanguageSchoolConflictException("reCAPTCHA verifikacija nije uspjela. Pokušajte ponovo.");

        var email = request.Email.Trim().ToLowerInvariant();

        // Check if user already exists
        var existingUser = await ctx.Users
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email, ct);

        if (existingUser is not null)
            throw new LanguageSchoolConflictException("Korisnik sa ovim emailom već postoji.");

        // Generate activation token
        var activationToken = Guid.NewGuid().ToString("N");

        // Create new user entity
        var newUser = new LanguageSchoolUserEntity
        {
            Email = email,
            Firstname = request.Firstname.Trim(),
            Lastname = request.Lastname.Trim(),
            Username = request.Username?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Address = request.Address?.Trim(),
            IsEnabled = true, // Allow login immediately
            IsEmailVerified = false, // But email not verified yet
            EmailVerificationToken = activationToken,
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24),
            IsEmployee = true, // Default role: Student/Employee
            IsAdmin = false,
            IsManager = false,
            TokenVersion = 0
        };

        // Hash password
        newUser.PasswordHash = hasher.HashPassword(newUser, request.Password);

        // Add user to database
        ctx.Users.Add(newUser);
        await ctx.SaveChangesAsync(ct);

        // Issue tokens
        var tokens = jwt.IssueTokens(newUser);

        ctx.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = tokens.RefreshTokenHash,
            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
            UserId = newUser.Id,
            Fingerprint = request.Fingerprint
        });

        await ctx.SaveChangesAsync(ct);

        // Send activation email (fire and forget - don't block registration)
        _ = emailService.SendActivationEmailAsync(newUser.Email, activationToken, ct);

        return new RegisterCommandDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshTokenRaw,
            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc
        };
    }
}
