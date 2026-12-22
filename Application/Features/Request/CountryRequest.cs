using FluentValidation;

namespace Application.Features.Countries
{
    public class CountryRequest
    {
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string? CurrencyCode { get; set; }
        public string? Description { get; set; }
    }

    public class CountryRequestValidator : AbstractValidator<CountryRequest>
    {
        public CountryRequestValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("Country code is required.")
                .Length(2, 3).WithMessage("Country code must be 2 or 3 characters.")
                .Matches("^[A-Za-z]+$").WithMessage("Country code must contain only letters.");

            RuleFor(x => x.CountryName)
                .NotEmpty().WithMessage("Country name is required.")
                .MaximumLength(100);

            RuleFor(x => x.CurrencyCode)
                .MaximumLength(3)
                .When(x => !string.IsNullOrWhiteSpace(x.CurrencyCode));

            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
