using AutomationDemo.Worker.DTO;

namespace AutomationDemo.Worker.Mocks;

/// <summary>
/// Hardcoded cars for M2 (Worker → API over HTTP), used until Playwright scrapes real ones in M3.
/// Values are based on the test site's listing and detail pages.
/// Delete this class once the scraper produces real data.
/// </summary>
public static class FakeCars
{ 
    public static List<ScrapedCarDto> Create() =>
    [
        // 1. Complete car: every field filled, like a successful detail-page scrape.
        new()
        {
            ExternalId = "c001",
            Name = "Mercedes-Benz W123 280E",
            Description = "Uncompromising Stuttgart saloon",
            Make = "Mercedes-Benz",
            Year = 1955,
            BasePrice = 228511m,
            Status = "Available",
            RarityRating = 3,
            Engine = "Flat-6",
            HorsePower = 245,
            MileageKm = 104338,
            CountryOrigin = "United Kingdom",
            DriveTrain = "AWD",
            Condition = "Project",
            ExteriorColor = "Black",
            BodyStyle = "Hatchback",
            CarPrices = [] // price variants arrive in M5a
        },

        // 2. Partial car: only listing-page fields, detail fields left null.
        //    Should still be saved: optional data is optional.
        new()
        {
            ExternalId = "c005",
            Name = "Ferrari F40",
            Description = "Raw Prancing Horse icon",
            Make = "Ferrari",
            Year = 1984,
            BasePrice = 277672m,
            Status = "Reserved",
            MileageKm = 141828,
            CountryOrigin = "Italy"
        },

        // 3. Broken car: no ExternalId, like a selector that failed to match.
        //    The API should count it as an error without rejecting the batch.
        new()
        {
            ExternalId = "",
            Name = "Nissan 300ZX Z31",
            Make = "Nissan",
            Year = 1966,
            BasePrice = 104195m,
            Status = "Sold"
        }
    ];
}
