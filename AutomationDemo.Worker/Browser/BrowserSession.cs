using Microsoft.Playwright;

namespace AutomationDemo.Worker.Browser;

public sealed class BrowserSession
{
    private readonly IPlaywright _playwright;
    private readonly IBrowser _browser;
    private readonly IBrowserContext _context;

    public IPage Page { get; }

    // (A) Private: the only way to get a session is CreateAsync.
    private BrowserSession(IPlaywright playwright, IBrowser browser, IBrowserContext context, IPage page)
    {
        _playwright = playwright;
        _browser = browser;
        _context = context;
        Page = page;
    }

    public static async Task<BrowserSession> CreateAsync(BrowserOptions options, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var playwright = await Playwright.CreateAsync();
        IBrowser? browser = null;

        try
        {
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = options.Headless,
                SlowMo = options.SlowMoMs
            });

            var context = await browser.NewContextAsync();
            context.SetDefaultTimeout(options.TimeoutSeconds * 1000);

            var page = await context.NewPageAsync();

            return new BrowserSession(playwright, browser, context, page);
        }
        catch
        {
            // (C) Something failed halfway: clean up whatever was already created, then rethrow.
            if (browser is not null)
                await browser.DisposeAsync();
            playwright.Dispose();
            throw;
        }
    }

    // (D) Tears everything down, from the inside out.
    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        await _browser.DisposeAsync();
        _playwright.Dispose();
    }
}