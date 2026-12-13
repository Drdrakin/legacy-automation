using AutomationDemo.Worker.ApiClient.ScrapedItems;
using AutomationDemo.Worker.Mocks;
using AutomationDemo.Worker.Scraping;

namespace AutomationDemo.Worker;

/// <summary>
/// M2: runs a single send of fake cars to the API, then stops the host.
/// Scheduling (a loop or timer) is out of MVP scope.
/// </summary>
public class ScrapingWorker : BackgroundService
{
    private readonly ILogger<ScrapingWorker> _logger;
    private readonly ScrapedItemsApiClient _apiClient;
    private readonly CarScraper _carScraper;
    private readonly IHostApplicationLifetime _lifetime;

    public ScrapingWorker(
        ILogger<ScrapingWorker> logger,
        ScrapedItemsApiClient apiClient,
        IHostApplicationLifetime lifetime,
        CarScraper carScraper)
    {
        _logger = logger;
        _apiClient = apiClient;
        _lifetime = lifetime;
        _carScraper = carScraper;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var cars = await _carScraper.ScrapeCars(stoppingToken);
            _logger.LogInformation("Run started, sending {Count} cars", cars.Count);

            var result = await _apiClient.SendCarsAsync(cars, stoppingToken);

            _logger.LogInformation(
                "Run finished. Total: {Total} Saved: {Saved} Errors: {Errors}",
                result.ItemsTotal, result.ItemsSaved, result.ItemsErrors);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The host is shutting down (e.g. Ctrl+C). Stopping is not a failure.
            _logger.LogInformation("Run cancelled because the application is stopping");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Run failed while sending cars to the API");
            Environment.ExitCode = 1;
        }
        finally
        {
            _lifetime.StopApplication();
        }
    }
}
