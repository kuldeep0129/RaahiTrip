using FluentValidation;

namespace Application.Features.States
{
    public class StateRequest
    {
        public string StateCode { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CountryId { get; set; }
    }

    public class StateRequestValidator : AbstractValidator<StateRequest>
    {
        public StateRequestValidator()
        {
            RuleFor(x => x.CountryId).GreaterThan(0).WithMessage("Please select a valid country.");

            RuleFor(x => x.StateCode)
                .NotEmpty().WithMessage("State code is required.")
                .MaximumLength(10)
                .Matches("^[A-Za-z0-9-]+$")
                .WithMessage("State code can contain only letters, digits and hyphen.");

            RuleFor(x => x.StateName).NotEmpty().WithMessage("State name is required.").MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
