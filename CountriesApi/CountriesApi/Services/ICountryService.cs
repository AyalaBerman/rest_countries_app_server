using CountriesApi.Models;

namespace CountriesApi.Services;

public interface ICountryService
{
    Task<List<CountryDto>> GetAsianCountriesAsync();
    Task<CountryDto?> GetAsianCountryByNameAsync(string name);
}
