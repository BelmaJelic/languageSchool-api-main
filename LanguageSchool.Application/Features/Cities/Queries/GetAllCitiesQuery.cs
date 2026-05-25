using LanguageSchool.Application.Features.Cities.DTOs;

namespace LanguageSchool.Application.Features.Cities.Queries;

public sealed record GetAllCitiesQuery : IRequest<List<CityDto>>;

public sealed class GetAllCitiesQueryHandler : IRequestHandler<GetAllCitiesQuery, List<CityDto>>
{
    private readonly IAppDbContext _context;

    public GetAllCitiesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityDto>> Handle(GetAllCitiesQuery request, CancellationToken ct)
    {
        return await _context.Cities
            .Where(c => !c.IsDeleted)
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
