using AutomationDemo.Worker;
using AutomationDemo.Worker.ApiClient.ScrapedItems;
using AutomationDemo.Worker;
using AutomationDemo.Worker.Browser;
using AutomationDemo.Worker.Scraping;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<ScrapedItemsApiOptions>()
    .BindConfiguration(ScrapedItemsApiOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
    
builder.Services.AddOptions<BrowserOptions>()
    .BindConfiguration(BrowserOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<ScrapedItemsApiClient>((services, client) =>
{
    var options = services.GetRequiredService<IOptions<ScrapedItemsApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

builder.Services.AddSingleton<CarScraper>();

builder.Services.AddHostedService<ScrapingWorker>();

var host = builder.Build();
host.Run();
