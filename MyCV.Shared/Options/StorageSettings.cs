namespace MyCV.Shared.Options;

public class StorageSettings
{
    public string Provider { get; set; } = Constants.StorageProviderLocal;
    public string BasePath { get; set; } = "uploads";
    public string? PublicBaseUrl { get; set; }
    public MinioSettings Minio { get; set; } = new();
}

public class MinioSettings
{
    public string Endpoint { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string Bucket { get; set; } = "novu-media";
    public bool WithSsl { get; set; }
}

