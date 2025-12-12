using PuppeteerSharp;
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
        await new BrowserFetcher().DownloadAsync();

        var launchOptions = new LaunchOptions
        {
            Headless = true,
            ExecutablePath = _settings.ChromeExecutablePath
        };

        using var browser = await Puppeteer.LaunchAsync(launchOptions);
        await using var page = await browser.NewPageAsync();
        await page.GoToAsync(url, WaitUntilNavigation.Networkidle0);
        var pdf = await page.PdfDataAsync(new PdfOptions { PrintBackground = true });
        return pdf;
    }
}

