using System.ComponentModel.DataAnnotations;

namespace AutomationDemo.Worker.ApiClient.ScrapedItems;

public class ScrapedItemsApiOptions
{
    public const string SectionName = "ScrapedItemsApi";

    [Required, Url]
    public string BaseUrl { get; set; } = "";

    [Range(1, 300)]
    public int TimeoutSeconds { get; set; } = 30;
    
}
    