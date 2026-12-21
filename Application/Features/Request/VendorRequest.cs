using Domain.Common.Constants;
using FluentValidation;

namespace Application.Features.Vendor.Commands
{
    public class VendorRequest
    {
        public string VendorName { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty;
        public string? GSTNumber { get; set; }
        public string BusinessAddress { get; set; } = string.Empty;
    }

    public class VendorRequestValidator : AbstractValidator<VendorRequest>
    {
        public VendorRequestValidator()
        {
            RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150);

            RuleFor(x => x.BusinessType)
                .Must(x => BusinessTypes.All.Contains(x))
                .WithMessage($"Business type must be one of: {string.Join(", ", BusinessTypes.All)}.");

            RuleFor(x => x.GSTNumber)
                .Matches("^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z][1-9A-Za-z][Zz][0-9A-Za-z]$")
                .When(x => !string.IsNullOrWhiteSpace(x.GSTNumber))
                .WithMessage("GST number is not valid.");

            RuleFor(x => x.BusinessAddress).NotEmpty().MaximumLength(500);
        }
    }
}
