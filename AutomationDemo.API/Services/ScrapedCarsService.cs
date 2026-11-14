using AutomationDemo.API.DTO;
using Microsoft.AspNetCore.Mvc;

namespace AutomationDemo.API.Services;

public class ScrapedCarsService
{
    public async Task<CarResponseDto> SaveCar(List<ScrapedCarDto> scrapperDto)
    {
        var response = new CarResponseDto(scrapperDto);
        
        return response;
    }
}