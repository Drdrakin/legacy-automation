using AutomationDemo.API.DTO;

namespace AutomationDemo.API.Services;

public class ScrapedCarsService
{
    public CarResponseDto SaveCar(List<ScrapedCarDto> scrapperDto)
    {
        var response = new CarResponseDto();

        foreach (var car in scrapperDto)
        {
            if (string.IsNullOrWhiteSpace(car.ExternalId))
                response.ItemsErrors += 1;
            else
                response.ItemsSaved += 1;
        }
        response.ItemsTotal = scrapperDto.Count;

        return response;
    }
}