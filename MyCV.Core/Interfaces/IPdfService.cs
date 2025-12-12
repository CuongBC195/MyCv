namespace MyCV.Core.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateFromUrlAsync(string url, CancellationToken cancellationToken = default);
}

