using CountriesApi.Services;
using CountriesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CountriesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountriesController(ICountryService service) : ControllerBase
{
    private readonly ICountryService _service = service;

    [HttpGet("asia")]
    public async Task<ActionResult<List<CountryDto>>> GetAsianCountries()
    {
        try
        {
            var countries = await _service.GetAsianCountriesAsync();
            return Ok(countries);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, $"API Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Server Error: {ex.Message}");
        }
    }

    [HttpGet("asia/{name}")]
    public async Task<ActionResult<CountryDto>> GetAsianCountryByName(string name)
    {
        try
        {
            var country = await _service.GetAsianCountryByNameAsync(name);
            if (country is null) return NotFound("Country not found");
            return Ok(country);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, $"API Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Server Error: {ex.Message}");
        }
    }
}
