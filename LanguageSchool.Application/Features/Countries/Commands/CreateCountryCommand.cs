using LanguageSchool.Application.Features.Countries.DTOs;
using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Countries.Commands;

public sealed record CreateCountryCommand(CreateCountryDto Dto) : IRequest<int>;

public sealed class CreateCountryCommandHandler : IRequestHandler<CreateCountryCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateCountryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateCountryCommand request, CancellationToken ct)
    {
        var country = new CountryEntity
        {
            Name = request.Dto.Name
        };

        _context.Countries.Add(country);
        await _context.SaveChangesAsync(ct);

        return country.Id;
    }
}

public sealed class CreateCountryCommandValidator : AbstractValidator<CreateCountryCommand>
{
    public CreateCountryCommandValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Country name is required")
            .MinimumLength(CountryEntity.Constraints.NameMinLength)
            .WithMessage($"Country name must be at least {CountryEntity.Constraints.NameMinLength} characters")
            .MaximumLength(CountryEntity.Constraints.NameMaxLength)
            .WithMessage($"Country name must not exceed {CountryEntity.Constraints.NameMaxLength} characters");
    }
}
