using CountriesApi.Models;

namespace CountriesApi.Repositories;

public interface ICountryRepository
{
    Task<List<RestCountry>> GetAllCountriesAsync();
}
