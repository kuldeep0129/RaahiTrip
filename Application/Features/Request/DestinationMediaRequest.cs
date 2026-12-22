using FluentValidation;

namespace Application.Features.DestinationMedia
{
    public class DestinationMediaRequest
    {
        public int DestinationId { get; set; }
        public string MediaType { get; set; } = string.Empty;
        public string? DestinationName { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public int? DisplayOrder { get; set; }
    }

    public class DestinationMediaRequestValidator : AbstractValidator<DestinationMediaRequest>
    {
        public DestinationMediaRequestValidator()
        {
            RuleFor(x => x.DestinationId).GreaterThan(0).WithMessage("Please select a valid destination.");

            RuleFor(x => x.MediaType).NotEmpty().WithMessage("Media type is required.").MaximumLength(50);

            RuleFor(x => x.DestinationName).MaximumLength(150);

            RuleFor(x => x.FilePath).NotEmpty().WithMessage("File path is required.").MaximumLength(2048);

            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0)
                .When(x => x.DisplayOrder.HasValue);
        }
    }
}
