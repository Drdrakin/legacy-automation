using System.ComponentModel.DataAnnotations;

namespace AutomationDemo.Worker.Browser;

public class BrowserOptions
{
    public const string SectionName = "Browser";

    public bool Headless { get; set; } = true;

    [Range(0, 5000)]
    public int SlowMoMs { get; set; } = 0;

    [Range(1, 300)]
    public int TimeoutSeconds { get; set; } = 30;
}