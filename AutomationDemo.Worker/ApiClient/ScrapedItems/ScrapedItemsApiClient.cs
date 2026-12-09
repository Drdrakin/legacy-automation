using System.Net.Http.Json;
using AutomationDemo.Worker.DTO;

namespace AutomationDemo.Worker.ApiClient.ScrapedItems;

public class ScrapedItemsApiClient
{
    private readonly HttpClient _http;

    public ScrapedItemsApiClient(HttpClient http) => _http = http; // already has BaseAddress + Timeout

    public async Task<CarResponseDTO> SendCarsAsync(List<ScrapedCarDto> carsDto, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await _http.PostAsJsonAsync("api/scraped-items/cars", carsDto, cancellationToken);

        response.EnsureSuccessStatusCode();

        // A null result means the API answered 2xx with a "null" JSON body, which breaks its contract.
        // An empty body makes ReadFromJsonAsync throw a JsonException, which the caller also logs as a failure.
        return await response.Content.ReadFromJsonAsync<CarResponseDTO>(cancellationToken)
               ?? throw new InvalidOperationException(
                   $"The API returned {(int)response.StatusCode} with no result body for POST api/scraped-items/cars.");
    }
}