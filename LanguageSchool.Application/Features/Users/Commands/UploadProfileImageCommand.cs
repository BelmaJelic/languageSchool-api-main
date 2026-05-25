namespace LanguageSchool.Application.Features.Users.Commands;

public sealed record UploadProfileImageCommand(
    int UserId,
    Stream FileStream,
    string FileName,
    string ContentType) : IRequest<string>;

public sealed class UploadProfileImageCommandHandler : IRequestHandler<UploadProfileImageCommand, string>
{
    private readonly IAppDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public UploadProfileImageCommandHandler(IAppDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<string> Handle(UploadProfileImageCommand request, CancellationToken ct)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted, ct);

        if (user is null)
            throw new NotFoundException(nameof(LanguageSchoolUserEntity), request.UserId);

        if (!string.IsNullOrEmpty(user.ProfileImagePath))
        {
            await _fileStorage.DeleteFileAsync(user.ProfileImagePath, ct);
        }

        var filePath = await _fileStorage.UploadFileAsync(
            request.FileStream,
            request.FileName,
            request.ContentType,
            ct);

        user.ProfileImagePath = filePath;
        user.ModifiedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return _fileStorage.GetFileUrl(filePath);
    }
}

public sealed class UploadProfileImageCommandValidator : AbstractValidator<UploadProfileImageCommand>
{
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/gif", "image/webp" };
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public const long MaxFileSize = 5 * 1024 * 1024;

    public UploadProfileImageCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("User ID must be greater than 0.");

        RuleFor(x => x.ContentType)
            .Must(ct => AllowedContentTypes.Contains(ct.ToLower()))
            .WithMessage("Only JPEG, PNG, GIF and WebP images are allowed.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File name is required.")
            .Must(fn => AllowedExtensions.Contains(System.IO.Path.GetExtension(fn).ToLowerInvariant()))
            .WithMessage("File extension is not allowed.");

        RuleFor(x => x.FileStream)
            .Must(s => s != null && s.Length <= MaxFileSize)
            .WithMessage($"File exceeds maximum size of {MaxFileSize} bytes.");
    }
}
