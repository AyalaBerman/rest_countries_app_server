namespace CountriesApi.Models;

public record RestCountry(
    string? Name,
    string? Capital,
    string? Region,
    string? Flag,
    List<Currency>? Currencies
);
