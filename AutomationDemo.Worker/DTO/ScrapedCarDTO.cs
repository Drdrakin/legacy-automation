namespace AutomationDemo.Worker.DTO;

public class ScrapedCarDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? RarityRating { get; set; }
    public string? ExteriorColor { get; set; }
    public decimal BasePrice { get; set; }
    public string? ExternalId { get; set; }
    public int? HorsePower { get; set; }
    public string? Engine { get; set; }
    public int? MileageKm { get; set; }
    public string? Make { get; set; }
    public int? Year { get; set; }
    public string? Status { get; set; }
    public string? CountryOrigin { get; set; }
    public string? DriveTrain { get; set; }
    public string? Condition {get; set;}
    public string? BodyStyle { get; set; }
    public List<CarPriceDto> CarPrices { get; set; } = [];
}

public class CarPriceDto
{
    public decimal Price { get; set; }
    public string? Color { get; set; }
    public string? Transmission { get; set; }
}