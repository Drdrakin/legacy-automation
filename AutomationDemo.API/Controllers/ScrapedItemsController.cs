using AutomationDemo.API.DTO;
using AutomationDemo.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutomationDemo.API.Controllers;

[ApiController]
[Route("api/scraped-items")]
public class ScrapedItemsController : ControllerBase
{
    private readonly ScrapedCarsService _scrapedCarsService;
    
    public ScrapedItemsController(ScrapedCarsService scrapedCarsService)
    {
        _scrapedCarsService = scrapedCarsService;
    }
    
    [HttpPost]
    [Route("/car")]
    public async Task<IActionResult> SaveScrapItem(List<ScrapedCarDto> scraperDto)
    {
        var result = await _scrapedCarsService.SaveCar(scraperDto);
        
        return Created("/api/scraped-items/car", result);
    }
}