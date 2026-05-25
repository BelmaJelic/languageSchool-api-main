using LanguageSchool.Application.Features.Cities.DTOs;
using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Cities.Commands;

public sealed record CreateCityCommand(CreateCityDto Dto) : IRequest<int>;

public sealed class CreateCityCommandHandler : IRequestHandler<CreateCityCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateCityCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateCityCommand request, CancellationToken ct)
    {
        // Verify that Country exists
        var countryExists = await _context.Countries
            .AnyAsync(c => c.Id == request.Dto.CountryId && !c.IsDeleted, ct);

        if (!countryExists)
        {
            throw new NotFoundException(nameof(CountryEntity), request.Dto.CountryId);
        }

        var city = new CityEntity
        {
            Name = request.Dto.Name,
            CountryId = request.Dto.CountryId
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync(ct);

        return city.Id;
    }
}

public sealed class CreateCityCommandValidator : AbstractValidator<CreateCityCommand>
{
    public CreateCityCommandValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("City name is required")
            .MinimumLength(CityEntity.Constraints.NameMinLength)
            .WithMessage($"City name must be at least {CityEntity.Constraints.NameMinLength} characters")
            .MaximumLength(CityEntity.Constraints.NameMaxLength)
            .WithMessage($"City name must not exceed {CityEntity.Constraints.NameMaxLength} characters");

        RuleFor(x => x.Dto.CountryId)
            .GreaterThan(0).WithMessage("Country ID must be greater than 0");
    }
}
