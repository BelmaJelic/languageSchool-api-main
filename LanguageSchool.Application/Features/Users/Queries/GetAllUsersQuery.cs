using LanguageSchool.Application.Features.Users.DTOs;

namespace LanguageSchool.Application.Features.Users.Queries;

public sealed record GetAllUsersQuery : IRequest<List<UserDto>>;

public sealed class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IAppDbContext _context;

    public GetAllUsersQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        return await _context.Users
            .Where(u => !u.IsDeleted)
            .OrderBy(u => u.Email)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.Firstname,
                LastName = u.Lastname,
                Role = u.IsAdmin ? "Admin" : u.IsManager ? "Manager" : u.IsEmployee ? "Employee" : "User",
                CreatedAtUtc = u.CreatedAtUtc,
                ModifiedAtUtc = u.ModifiedAtUtc
            })
            .ToListAsync(ct);
    }
}
