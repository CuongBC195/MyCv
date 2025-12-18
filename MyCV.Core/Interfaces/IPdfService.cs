namespace MyCV.Core.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateFromUrlAsync(string url, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateFromHtmlAsync(string html, CancellationToken cancellationToken = default);
}

