using LanguageSchool.Application.Features.Countries.DTOs;

namespace LanguageSchool.Application.Features.Countries.Queries;

public sealed record GetCountryByIdQuery(int Id) : IRequest<CountryDto>;

public sealed class GetCountryByIdQueryHandler : IRequestHandler<GetCountryByIdQuery, CountryDto>
{
    private readonly IAppDbContext _context;

    public GetCountryByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CountryDto> Handle(GetCountryByIdQuery request, CancellationToken ct)
    {
        var dto = await _context.Countries
            .Where(c => c.Id == request.Id && !c.IsDeleted)
            .Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name,
                CreatedAtUtc = c.CreatedAtUtc,
                ModifiedAtUtc = c.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new NotFoundException("Country", request.Id);
        return dto;
    }
}
