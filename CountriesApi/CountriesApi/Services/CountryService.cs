using CountriesApi.Models;
using CountriesApi.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace CountriesApi.Services;

public class CountryService(ICountryRepository repo, IMemoryCache cache, ILogger<CountryService> logger) : ICountryService
{
    private readonly ICountryRepository _repo = repo;
    private readonly IMemoryCache _cache = cache;
    private readonly ILogger<CountryService> _logger = logger;

    private const string CacheKey = "AllCountries";

    public async Task<List<CountryDto>> GetAsianCountriesAsync()
    {
        _logger.LogInformation("Fetching Asian countries");

        var countries = await GetAllCountriesCachedAsync();

        var asian = countries
            .Where(c => string.Equals(c.Region, "Asia", StringComparison.OrdinalIgnoreCase))
            .Select(c => new CountryDto(
                c.Name ?? "Unknown",
                c.Capital,
                c.Flag,
                c.Currencies
            ))
            .OrderBy(c => c.Name)
            .ToList();

        _logger.LogInformation("Returning {Count} Asian countries", asian.Count);
        return asian;
    }

    public async Task<CountryDto?> GetAsianCountryByNameAsync(string name)
    {
        _logger.LogInformation("Fetching details for country = {Name}", name);

        var countries = await GetAllCountriesCachedAsync();

        var match = countries
            .Where(c => string.Equals(c.Region, "Asia", StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

        if (match == null)
        {
            _logger.LogWarning("Country not found: {Name}", name);
            return null;
        }

        return new CountryDto(match.Name ?? "Unknown", match.Capital, match.Flag, match.Currencies);
    }

    private async Task<List<RestCountry>> GetAllCountriesCachedAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out List<RestCountry>? countries))
        {
            _logger.LogInformation("Cache miss – fetching countries from external API");

            countries = await _repo.GetAllCountriesAsync();

            _cache.Set(CacheKey, countries, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            });
        }
        else
        {
            _logger.LogInformation("Cache hit – returning countries from memory");
        }

        return countries!;
    }

}
