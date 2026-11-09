using AutomationDemo.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<ScrapingWorker>();

var host = builder.Build();
host.Run();