using LanguageSchool.Application.Features.Countries.DTOs;

namespace LanguageSchool.Application.Features.Countries.Queries;

public sealed record GetAllCountriesQuery : IRequest<List<CountryDto>>;

public sealed class GetAllCountriesQueryHandler : IRequestHandler<GetAllCountriesQuery, List<CountryDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCountriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CountryDto>> Handle(GetAllCountriesQuery request, CancellationToken ct)
    {
        return await _context.Countries
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
