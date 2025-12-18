using PuppeteerSharp;
using PuppeteerSharp.BrowserData;
using MyCV.Core.Interfaces;
using MyCV.Shared.Options;

namespace MyCV.Infrastructure.Pdf;

public class PuppeteerPdfService : IPdfService
{
    private readonly PdfSettings _settings;

    public PuppeteerPdfService(PdfSettings settings)
    {
        _settings = settings;
    }

    public async Task<byte[]> GenerateFromUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        var launchOptions = new LaunchOptions
        {
            Headless = true,
            ExecutablePath = _settings.ChromeExecutablePath
        };

        if (string.IsNullOrWhiteSpace(launchOptions.ExecutablePath))
        {
            launchOptions.ExecutablePath = null;
            launchOptions.Channel = ChromeReleaseChannel.Stable;
        }

        // #region agent log
        try
        {
            File.AppendAllText("/Users/bcc/MyProject/Novu3Do/.cursor/debug.log",
                $"{{\"sessionId\":\"debug-session\",\"runId\":\"pdf-debug-1\",\"hypothesisId\":\"H2\",\"location\":\"PuppeteerPdfService.GenerateFromUrlAsync\",\"message\":\"launching\",\"data\":{{\"url\":\"{url}\",\"exe\":\"{launchOptions.ExecutablePath}\",\"channel\":\"{launchOptions.Channel}\"}},\"timestamp\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}}}\n");
        }
        catch { }
        // #endregion

        using var browser = await Puppeteer.LaunchAsync(launchOptions);
        await using var page = await browser.NewPageAsync();
        await page.GoToAsync(url, WaitUntilNavigation.Networkidle0);
        var pdf = await page.PdfDataAsync(new PdfOptions { PrintBackground = true });
        // #region agent log
        try
        {
            File.AppendAllText("/Users/bcc/MyProject/Novu3Do/.cursor/debug.log",
                $"{{\"sessionId\":\"debug-session\",\"runId\":\"pdf-debug-1\",\"hypothesisId\":\"H3\",\"location\":\"PuppeteerPdfService.GenerateFromUrlAsync\",\"message\":\"pdf-bytes\",\"data\":{{\"bytes\":{pdf.Length}}},\"timestamp\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}}}\n");
        }
        catch { }
        // #endregion
        return pdf;
    }

    public async Task<byte[]> GenerateFromHtmlAsync(string html, CancellationToken cancellationToken = default)
    {
        var launchOptions = new LaunchOptions
        {
            Headless = true,
            ExecutablePath = _settings.ChromeExecutablePath
        };

        if (string.IsNullOrWhiteSpace(launchOptions.ExecutablePath))
        {
            launchOptions.ExecutablePath = null;
            launchOptions.Channel = ChromeReleaseChannel.Stable;
        }

        // #region agent log
        try
        {
            File.AppendAllText("/Users/bcc/MyProject/Novu3Do/.cursor/debug.log",
                $"{{\"sessionId\":\"debug-session\",\"runId\":\"pdf-debug-1\",\"hypothesisId\":\"H2\",\"location\":\"PuppeteerPdfService.GenerateFromHtmlAsync\",\"message\":\"launching\",\"data\":{{\"htmlLength\":{html?.Length ?? 0},\"exe\":\"{launchOptions.ExecutablePath}\"}},\"timestamp\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}}}\n");
        }
        catch { }
        // #endregion

        using var browser = await Puppeteer.LaunchAsync(launchOptions);
        await using var page = await browser.NewPageAsync();
        await page.SetContentAsync(html);
        var pdf = await page.PdfDataAsync(new PdfOptions { PrintBackground = true });
        // #region agent log
        try
        {
            File.AppendAllText("/Users/bcc/MyProject/Novu3Do/.cursor/debug.log",
                $"{{\"sessionId\":\"debug-session\",\"runId\":\"pdf-debug-1\",\"hypothesisId\":\"H3\",\"location\":\"PuppeteerPdfService.GenerateFromHtmlAsync\",\"message\":\"pdf-bytes\",\"data\":{{\"bytes\":{pdf.Length}}},\"timestamp\":{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}}}\n");
        }
        catch { }
        // #endregion
        return pdf;
    }
}

