using LanguageSchool.Application.Abstractions;
using Microsoft.AspNetCore.Hosting;

namespace LanguageSchool.Infrastructure.Services;

public sealed class FileStorageService : IFileStorageService
{
    private readonly string _uploadPath;
    private readonly string _baseUrl;

    public const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    public FileStorageService(IWebHostEnvironment environment)
    {
        _uploadPath = Path.Combine(environment.WebRootPath ?? environment.ContentRootPath, "uploads");
        _baseUrl = "/uploads";

        if (!Directory.Exists(_uploadPath))
        {
            Directory.CreateDirectory(_uploadPath);
        }
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken ct = default)
    {
        // Whitelist extension
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("File extension is not allowed.");

        // Copy stream into memory to enforce size and magic-bytes validation
        await using var memory = new MemoryStream();
        await fileStream.CopyToAsync(memory, ct);
        if (memory.Length == 0)
            throw new InvalidOperationException("Empty file.");
        if (memory.Length > MaxFileSize)
            throw new InvalidOperationException($"File exceeds maximum size of {MaxFileSize} bytes.");

        memory.Position = 0;
        var header = new byte[12];
        var read = await memory.ReadAsync(header.AsMemory(0, 12), ct);
        memory.Position = 0;

        if (!IsValidImageMagic(header, read, extension))
            throw new InvalidOperationException("File content does not match an allowed image format.");

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";

        var subfolder = "images";
        var subfolderPath = Path.Combine(_uploadPath, subfolder);

        if (!Directory.Exists(subfolderPath))
        {
            Directory.CreateDirectory(subfolderPath);
        }

        var filePath = Path.Combine(subfolderPath, uniqueFileName);
        var relativePath = $"{subfolder}/{uniqueFileName}";

        await using (var fileStreamWriter = new FileStream(filePath, FileMode.Create))
        {
            await memory.CopyToAsync(fileStreamWriter, ct);
        }

        return relativePath;
    }

    public Task<bool> DeleteFileAsync(string filePath, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_uploadPath, filePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public string GetFileUrl(string filePath)
    {
        return $"{_baseUrl}/{filePath}";
    }

    private static bool IsValidImageMagic(byte[] header, int read, string extension)
    {
        if (read < 4) return false;

        // JPEG: FF D8 FF
        bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        // PNG: 89 50 4E 47 0D 0A 1A 0A
        bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        // GIF: 47 49 46 38 (GIF8)
        bool isGif = header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38;
        // WebP: "RIFF"...."WEBP"
        bool isWebp = read >= 12
            && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
            && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;

        return extension switch
        {
            ".jpg" or ".jpeg" => isJpeg,
            ".png" => isPng,
            ".gif" => isGif,
            ".webp" => isWebp,
            _ => false
        };
    }
}
