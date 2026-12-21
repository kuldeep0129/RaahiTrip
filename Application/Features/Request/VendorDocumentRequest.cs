using Domain.Common.Constants;
using FluentValidation;

namespace Application.Features.VendorDocument.Commands
{
    public class VendorDocumentRequest
    {
        public string DocumentType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }

    public class VendorDocumentRequestValidator : AbstractValidator<VendorDocumentRequest>
    {
        public VendorDocumentRequestValidator()
        {
            RuleFor(x => x.DocumentType)
                .Must(x => VendorDocumentTypes.All.Contains(x))
                .WithMessage($"Document type must be one of: {string.Join(", ", VendorDocumentTypes.All)}.");

            RuleFor(x => x.FilePath)
                .NotEmpty()
                .MaximumLength(2048)
                .Must(path => path != null && !path.Contains(".."))
                .WithMessage("File path is not valid.");
        }
    }
}
