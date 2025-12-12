using MyCV.Core.Interfaces;
using MyCV.Shared.Options;

namespace MyCV.Infrastructure.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly StorageSettings _settings;

    public LocalFileStorage(StorageSettings settings)
    {
        _settings = settings;
    }

    public async Task<string> UploadAsync(Stream stream, string path, string contentType, CancellationToken cancellationToken = default)
    {
        var basePath = _settings.BasePath;
        Directory.CreateDirectory(basePath);
        var fullPath = Path.Combine(basePath, path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = File.Create(fullPath);
        await stream.CopyToAsync(fileStream, cancellationToken);

        return _settings.PublicBaseUrl is not null
            ? $"{_settings.PublicBaseUrl.TrimEnd('/')}/{path.Replace("\\", "/")}"
            : fullPath;
    }

    public Task<bool> DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_settings.BasePath, path);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}

