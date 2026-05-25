using LanguageSchool.Application.Features.Cities.DTOs;

namespace LanguageSchool.Application.Features.Cities.Queries;

public sealed record GetCityByIdQuery(int Id) : IRequest<CityDto>;

public sealed class GetCityByIdQueryHandler : IRequestHandler<GetCityByIdQuery, CityDto>
{
    private readonly IAppDbContext _context;

    public GetCityByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CityDto> Handle(GetCityByIdQuery request, CancellationToken ct)
    {
        var dto = await _context.Cities
            .Where(c => c.Id == request.Id && !c.IsDeleted)
            .Include(c => c.Country)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                CountryId = c.CountryId,
                CountryName = c.Country.Name,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new NotFoundException("City", request.Id);
        return dto;
    }
}
