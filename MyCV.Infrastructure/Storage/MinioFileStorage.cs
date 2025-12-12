using Minio;
using Minio.DataModel.Args;
using MyCV.Core.Interfaces;
using MyCV.Shared.Options;

namespace MyCV.Infrastructure.Storage;

public class MinioFileStorage : IFileStorage
{
    private readonly IMinioClient _client;
    private readonly StorageSettings _settings;

    public MinioFileStorage(IMinioClient client, StorageSettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public async Task<string> UploadAsync(Stream stream, string path, string contentType, CancellationToken cancellationToken = default)
    {
        var bucket = _settings.Minio.Bucket;
        var putArgs = new PutObjectArgs()
            .WithBucket(bucket)
            .WithObject(path)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(contentType);
        await _client.PutObjectAsync(putArgs, cancellationToken).ConfigureAwait(false);
        return $"{_settings.PublicBaseUrl?.TrimEnd('/') ?? _settings.Minio.Endpoint}/{bucket}/{path}";
    }

    public async Task<bool> DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var bucket = _settings.Minio.Bucket;
        var args = new RemoveObjectArgs()
            .WithBucket(bucket)
            .WithObject(path);
        await _client.RemoveObjectAsync(args, cancellationToken).ConfigureAwait(false);
        return true;
    }
}

