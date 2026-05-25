namespace LanguageSchool.Application.Modules.Auth.Commands.Register;

/// <summary>
/// FluentValidation validator for <see cref="RegisterCommand"/>.
/// </summary>
public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(LanguageSchoolUserEntity.Constraints.EmailMaxLength)
            .WithMessage($"Email cannot exceed {LanguageSchoolUserEntity.Constraints.EmailMaxLength} characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.");

        RuleFor(x => x.Firstname)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(LanguageSchoolUserEntity.Constraints.FirstnameMaxLength)
            .WithMessage($"First name cannot exceed {LanguageSchoolUserEntity.Constraints.FirstnameMaxLength} characters.");

        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(LanguageSchoolUserEntity.Constraints.LastnameMaxLength)
            .WithMessage($"Last name cannot exceed {LanguageSchoolUserEntity.Constraints.LastnameMaxLength} characters.");

        RuleFor(x => x.Username)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.UsernameMaxLength)
            .WithMessage($"Username cannot exceed {LanguageSchoolUserEntity.Constraints.UsernameMaxLength} characters.")
            .When(x => x.Username is not null);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.PhoneMaxLength)
            .WithMessage($"Phone number cannot exceed {LanguageSchoolUserEntity.Constraints.PhoneMaxLength} characters.")
            .When(x => x.PhoneNumber is not null);

        RuleFor(x => x.Address)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.AddressMaxLength)
            .WithMessage($"Address cannot exceed {LanguageSchoolUserEntity.Constraints.AddressMaxLength} characters.")
            .When(x => x.Address is not null);

        RuleFor(x => x.Fingerprint)
            .MaximumLength(256).WithMessage("Fingerprint can be up to 256 characters long.")
            .When(x => x.Fingerprint is not null);
    }
}
