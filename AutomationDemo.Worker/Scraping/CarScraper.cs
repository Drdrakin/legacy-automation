using AutomationDemo.Worker.Browser;
using AutomationDemo.Worker.DTO;
using Microsoft.Extensions.Options;

namespace AutomationDemo.Worker.Scraping;

public class CarScraper
{
    private readonly IOptions<BrowserOptions> _browserOptions;

    public CarScraper(IOptions<BrowserOptions> browserOptions)
    {
        _browserOptions = browserOptions;
    }

    public async Task<List<ScrapedCarDto>> ScrapeCars(CancellationToken cancellationToken)
    {
        await using var session = await BrowserSession.CreateAsync(_browserOptions.Value, cancellationToken);

        await session.Page.GotoAsync("https://webscraper.io/test-sites/website-state-setup-login");

        return new List<ScrapedCarDto>();
    }
}