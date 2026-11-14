namespace AutomationDemo.API.DTO;

public class ScrapedCarDto
{
    public int TypeId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Rating { get; set; }
    public string? Color { get; set; }
    public int ExternalId { get; set; }
    public int HorsePower { get; set; }
    public string? Engine { get; set; }
    public int? MileageKm {get; set;}
    public string? Make { get; set; }
    public int Year { get; set; }
}