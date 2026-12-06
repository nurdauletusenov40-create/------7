namespace CampusConnect.Services;

public sealed record ImageUploadResult(string? RelativePath, string? Error)
{
    public bool Succeeded => RelativePath is not null;
}

public sealed class ProfileImageStorage
{
    public const long MaximumFileSize = 2 * 1024 * 1024;
    private const string RelativeDirectory = "App_Data/ProfileImages";
    private readonly string _absoluteDirectory;
    private readonly ILogger<ProfileImageStorage> _logger;

    public ProfileImageStorage(IWebHostEnvironment environment, ILogger<ProfileImageStorage> logger)
    {
        _absoluteDirectory = Path.Combine(environment.ContentRootPath, "App_Data", "ProfileImages");
        _logger = logger;
    }

    public async Task<ImageUploadResult> SaveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return new ImageUploadResult(null, "Бос файлды жүктеуге болмайды.");
        }

        if (file.Length > MaximumFileSize)
        {
            return new ImageUploadResult(null, "Файл өлшемі 2 МБ-тан аспауы керек.");
        }

        var extension = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png"))
        {
            return new ImageUploadResult(null, "Тек JPG, JPEG немесе PNG форматындағы суретті таңдаңыз.");
        }

        var expectedContentType = extension == ".png" ? "image/png" : "image/jpeg";
        if (!string.Equals(file.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            return new ImageUploadResult(null, "Файлдың MIME түрі оның кеңейтімімен сәйкес емес.");
        }

        await using var source = file.OpenReadStream();
        await using var buffer = new MemoryStream((int)Math.Min(file.Length, MaximumFileSize));
        var chunk = new byte[81920];
        long totalBytes = 0;
        int bytesRead;
        while ((bytesRead = await source.ReadAsync(chunk, cancellationToken)) > 0)
        {
            totalBytes += bytesRead;
            if (totalBytes > MaximumFileSize)
            {
                return new ImageUploadResult(null, "Файл өлшемі 2 МБ-тан аспауы керек.");
            }

            await buffer.WriteAsync(chunk.AsMemory(0, bytesRead), cancellationToken);
        }

        if (totalBytes == 0)
        {
            return new ImageUploadResult(null, "Бос файлды жүктеуге болмайды.");
        }

        if (!HasValidSignature(buffer.GetBuffer().AsSpan(0, checked((int)buffer.Length)), extension))
        {
            return new ImageUploadResult(null, "Файлдың ішкі мазмұны JPEG немесе PNG суретіне сәйкес емес.");
        }

        Directory.CreateDirectory(_absoluteDirectory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var absolutePath = Path.Combine(_absoluteDirectory, fileName);
        await File.WriteAllBytesAsync(absolutePath, buffer.ToArray(), cancellationToken);

        return new ImageUploadResult($"{RelativeDirectory}/{fileName}", null);
    }

    public string? ResolveStoredPath(string? relativePath)
    {
        const string prefix = RelativeDirectory + "/";
        if (relativePath is null || !relativePath.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var fileName = relativePath[prefix.Length..];
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (fileName != Path.GetFileName(fileName) ||
            extension is not (".jpg" or ".jpeg" or ".png") ||
            !Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _))
        {
            return null;
        }

        var root = Path.GetFullPath(_absoluteDirectory) + Path.DirectorySeparatorChar;
        var absolutePath = Path.GetFullPath(Path.Combine(_absoluteDirectory, fileName));
        return absolutePath.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? absolutePath : null;
    }

    public bool TryDelete(string? relativePath)
    {
        var absolutePath = ResolveStoredPath(relativePath);
        if (absolutePath is null || !File.Exists(absolutePath))
        {
            return true;
        }

        try
        {
            File.Delete(absolutePath);
            return true;
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "Профиль фотосын өшіру мүмкін болмады: {ImagePath}", relativePath);
            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(exception, "Профиль фотосын өшіруге рұқсат жоқ: {ImagePath}", relativePath);
            return false;
        }
    }

    private static bool HasValidSignature(ReadOnlySpan<byte> content, string extension)
    {
        ReadOnlySpan<byte> pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (extension == ".png")
        {
            return content.Length >= pngSignature.Length && content[..pngSignature.Length].SequenceEqual(pngSignature);
        }

        return content.Length >= 3 &&
               content[0] == 0xFF &&
               content[1] == 0xD8 &&
               content[2] == 0xFF;
    }
}
