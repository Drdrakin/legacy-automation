namespace AutomationDemo.API.DTO;

public class CarResponseDto
{
    public CarResponseDto(List<ScrapedCarDto> scrapedCars)
    {
        ScrapedCars = scrapedCars;
    }

    public int ItemsTotal { get; set; }
    public int ItemsSaved { get; set; }
    public int ItemsErrors { get; set; }
    
    public List<ScrapedCarDto> ScrapedCars { get; set; }
}