namespace MyCV.Core.Interfaces;

public interface IFileStorage
{
    Task<string> UploadAsync(Stream stream, string path, string contentType, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string path, CancellationToken cancellationToken = default);
}

