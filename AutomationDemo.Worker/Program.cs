using AutomationDemo.Worker;
using AutomationDemo.Worker.ApiClient.ScrapedItems;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<ScrapingWorker>();

builder.Services.AddOptions<ScrapedItemsApiOptions>()
    .BindConfiguration(ScrapedItemsApiOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
    
builder.Services.AddHttpClient<ScrapedItemsApiClient>((services, client) =>
{
    var options = services.GetRequiredService<IOptions<ScrapedItemsApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

var host = builder.Build();
host.Run();
