using LanguageSchool.Application.Features.Cities.DTOs;

namespace LanguageSchool.Application.Features.Cities.Queries;

public sealed record GetCitiesByCountryIdQuery(int CountryId) : IRequest<List<CityDto>>;

public sealed class GetCitiesByCountryIdQueryHandler : IRequestHandler<GetCitiesByCountryIdQuery, List<CityDto>>
{
    private readonly IAppDbContext _context;

    public GetCitiesByCountryIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityDto>> Handle(GetCitiesByCountryIdQuery request, CancellationToken ct)
    {
        return await _context.Cities
            .Where(c => c.CountryId == request.CountryId && !c.IsDeleted)
            .Include(c => c.Country)
            .OrderBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                CountryId = c.CountryId,
                CountryName = c.Country.Name,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
