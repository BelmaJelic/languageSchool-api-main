using LanguageSchool.Application.Features.Users.DTOs;
using LanguageSchool.Application.Common.Exceptions;
using LanguageSchool.Domain.Entities.Identity;

namespace LanguageSchool.Application.Features.Users.Queries;

public sealed record GetUserByIdQuery(int Id) : IRequest<UserDto>;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IAppDbContext _context;

    public GetUserByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await _context.Users
            .Where(u => u.Id == request.Id && !u.IsDeleted)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.Firstname,
                LastName = u.Lastname,
                Username = u.Username,
                Address = u.Address,
                PhoneNumber = u.PhoneNumber,
                ProfileImagePath = u.ProfileImagePath,
                CityId = u.CityId,
                CityName = u.City != null ? u.City.Name : null,
                Role = u.IsAdmin ? "Admin" : u.IsManager ? "Manager" : u.IsEmployee ? "Employee" : "User",
                CreatedAtUtc = u.CreatedAtUtc,
                ModifiedAtUtc = u.ModifiedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (user is null)
            throw new NotFoundException(nameof(LanguageSchoolUserEntity), request.Id);

        return user;
    }
}
