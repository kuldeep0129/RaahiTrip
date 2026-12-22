using FluentValidation;

namespace Application.Features.Destinations
{
    public class DestinationRequest
    {
        public int CityId { get; set; }
        public int? ParentDestinationId { get; set; }
        public string DestinationName { get; set; } = string.Empty;
    }

    public class DestinationRequestValidator : AbstractValidator<DestinationRequest>
    {
        public DestinationRequestValidator()
        {
            RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Please select a valid city.");

            RuleFor(x => x.DestinationName)
                .NotEmpty().WithMessage("Destination name is required.")
                .MaximumLength(150);

            RuleFor(x => x.ParentDestinationId)
                .GreaterThan(0).When(x => x.ParentDestinationId.HasValue)
                .WithMessage("Invalid parent destination ID.");
        }
    }
}
