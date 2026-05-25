using LanguageSchool.Application.Features.Users.DTOs;

namespace LanguageSchool.Application.Features.Users.Commands;

public sealed record UpdateUserCommand(UpdateUserDto Dto) : IRequest;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IAppDbContext _context;

    public UpdateUserCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Dto.Id && !u.IsDeleted, ct);

        if (user is null)
            throw new NotFoundException(nameof(LanguageSchoolUserEntity), request.Dto.Id);

        // Update only provided fields
        if (request.Dto.FirstName is not null)
            user.Firstname = request.Dto.FirstName;

        if (request.Dto.LastName is not null)
            user.Lastname = request.Dto.LastName;

        if (request.Dto.Username is not null)
            user.Username = request.Dto.Username;

        if (request.Dto.Address is not null)
            user.Address = request.Dto.Address;

        if (request.Dto.PhoneNumber is not null)
            user.PhoneNumber = request.Dto.PhoneNumber;

        if (request.Dto.ClearCity)
        {
            user.CityId = null;
        }
        else if (request.Dto.CityId.HasValue)
        {
            var cityExists = await _context.Cities
                .AnyAsync(c => c.Id == request.Dto.CityId.Value && !c.IsDeleted, ct);
            if (!cityExists)
                throw new NotFoundException("City", request.Dto.CityId.Value);

            user.CityId = request.Dto.CityId;
        }

        user.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(x => x.Dto.FirstName)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.FirstnameMaxLength)
            .When(x => x.Dto.FirstName is not null);

        RuleFor(x => x.Dto.LastName)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.LastnameMaxLength)
            .When(x => x.Dto.LastName is not null);

        RuleFor(x => x.Dto.Username)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.UsernameMaxLength)
            .When(x => x.Dto.Username is not null);

        RuleFor(x => x.Dto.Address)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.AddressMaxLength)
            .When(x => x.Dto.Address is not null);

        RuleFor(x => x.Dto.PhoneNumber)
            .MaximumLength(LanguageSchoolUserEntity.Constraints.PhoneMaxLength)
            .When(x => x.Dto.PhoneNumber is not null);
    }
}
