using LanguageSchool.Application.Features.Cities.DTOs;
using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Cities.Commands;

public sealed record UpdateCityCommand(UpdateCityDto Dto) : IRequest;

public sealed class UpdateCityCommandHandler : IRequestHandler<UpdateCityCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCityCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCityCommand request, CancellationToken ct)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.Id == request.Dto.Id && !c.IsDeleted, ct);

        if (city == null)
        {
            throw new NotFoundException(nameof(CityEntity), request.Dto.Id);
        }

        // Verify that Country exists if changing
        if (city.CountryId != request.Dto.CountryId)
        {
            var countryExists = await _context.Countries
                .AnyAsync(c => c.Id == request.Dto.CountryId && !c.IsDeleted, ct);

            if (!countryExists)
            {
                throw new NotFoundException(nameof(CountryEntity), request.Dto.CountryId);
            }
        }

        city.Name = request.Dto.Name;
        city.CountryId = request.Dto.CountryId;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class UpdateCityCommandValidator : AbstractValidator<UpdateCityCommand>
{
    public UpdateCityCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("City ID must be greater than 0");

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
