namespace CountriesApi.Models;

public record CountryDto(
    string Name,
    string? Capital,
    string? Flag,
    List<Currency>? Currencies
);
