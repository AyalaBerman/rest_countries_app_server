using CountriesApi.Models;
using CountriesApi.Services;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CountriesApi.Repositories;

public class CountryRepository(HttpClient http, ILogger<CountryService> logger) : ICountryRepository
{
    const string API_ROUTE = "https://restcountries.com/v2/all?fields=name,capital,region,flag,currencies";
    
    private readonly HttpClient _http = http;
    private readonly ILogger<CountryService> _logger = logger;

    public async Task<List<RestCountry>> GetAllCountriesAsync()
    {
        try
        {
            using var resp = await _http.GetAsync(API_ROUTE);
            resp.EnsureSuccessStatusCode();

            var countries = await resp.Content.ReadFromJsonAsync<List<RestCountry>>();
            return countries ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError($"HTTP Error: {ex.Message}");
            return [];
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError($"Unsupported content type: {ex.Message}");
            return [];
        }
        catch (JsonException ex)
        {
            _logger.LogError($"JSON parsing error: {ex.Message}");
            return [];
        }
    }

}
