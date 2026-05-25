using LanguageSchool.Application.Features.Countries.DTOs;
using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Countries.Commands;

public sealed record UpdateCountryCommand(UpdateCountryDto Dto) : IRequest;

public sealed class UpdateCountryCommandHandler : IRequestHandler<UpdateCountryCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCountryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCountryCommand request, CancellationToken ct)
    {
        var country = await _context.Countries
            .FirstOrDefaultAsync(c => c.Id == request.Dto.Id && !c.IsDeleted, ct);

        if (country == null)
        {
            throw new NotFoundException(nameof(CountryEntity), request.Dto.Id);
        }

        country.Name = request.Dto.Name;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class UpdateCountryCommandValidator : AbstractValidator<UpdateCountryCommand>
{
    public UpdateCountryCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Country ID must be greater than 0");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Country name is required")
            .MinimumLength(CountryEntity.Constraints.NameMinLength)
            .WithMessage($"Country name must be at least {CountryEntity.Constraints.NameMinLength} characters")
            .MaximumLength(CountryEntity.Constraints.NameMaxLength)
            .WithMessage($"Country name must not exceed {CountryEntity.Constraints.NameMaxLength} characters");
    }
}
