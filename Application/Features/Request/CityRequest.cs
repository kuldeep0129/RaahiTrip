using FluentValidation;

namespace Application.Features.Cities
{
    public class CityRequest
    {
        public string? CityCode { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string? Pincode { get; set; }
        public string? Description { get; set; }
        public int StateId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }

    public class CityRequestValidator : AbstractValidator<CityRequest>
    {
        public CityRequestValidator()
        {
            RuleFor(x => x.CityName).NotEmpty().WithMessage("City name is required.").MaximumLength(100);

            RuleFor(x => x.CityCode).MaximumLength(20)
                .When(x => !string.IsNullOrWhiteSpace(x.CityCode));

            RuleFor(x => x.Pincode).MaximumLength(10)
                .When(x => !string.IsNullOrWhiteSpace(x.Pincode));

            RuleFor(x => x.Description).MaximumLength(500);

            RuleFor(x => x.StateId).GreaterThan(0).WithMessage("Please select a valid state.");

            RuleFor(x => x.Latitude).InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude).InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");
        }
    }
}
