using LanguageSchool.Domain.Entities.Location;

namespace LanguageSchool.Application.Features.Countries.Commands;

public sealed record DeleteCountryCommand(int Id) : IRequest;

public sealed class DeleteCountryCommandHandler : IRequestHandler<DeleteCountryCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCountryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCountryCommand request, CancellationToken ct)
    {
        var country = await _context.Countries
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, ct);

        if (country == null)
        {
            throw new NotFoundException(nameof(CountryEntity), request.Id);
        }

        // Soft delete
        country.IsDeleted = true;

        await _context.SaveChangesAsync(ct);
    }
}

public sealed class DeleteCountryCommandValidator : AbstractValidator<DeleteCountryCommand>
{
    public DeleteCountryCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Country ID must be greater than 0");
    }
}
