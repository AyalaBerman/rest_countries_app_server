using CountriesApi.Models;
using FluentValidation;

namespace CountriesApi.Validators;

public class CountryDtoValidator : AbstractValidator<CountryDto>
{
    public CountryDtoValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Country name is required")
            .MaximumLength(100);

        RuleFor(c => c.Capital)
            .MaximumLength(100);

        RuleForEach(c => c.Currencies).ChildRules(currency =>
        {
            currency.RuleFor(x => x.Name).NotEmpty().WithMessage("Currency name is required");
            currency.RuleFor(x => x.Code).MaximumLength(10);
        });
    }
}
