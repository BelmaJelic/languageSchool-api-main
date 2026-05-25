using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Cities.Commands;

public sealed record DeleteCityCommand(int Id) : IRequest;

public sealed class DeleteCityCommandHandler : IRequestHandler<DeleteCityCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCityCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCityCommand request, CancellationToken ct)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (city == null)
        {
            throw new NotFoundException(nameof(CityEntity), request.Id);
        }

        // Soft delete
        city.IsDeleted = true;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class DeleteCityCommandValidator : AbstractValidator<DeleteCityCommand>
{
    public DeleteCityCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("City ID must be greater than 0");
    }
}
