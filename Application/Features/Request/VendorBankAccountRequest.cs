using FluentValidation;

namespace Application.Features.VendorBankAccount.Commands
{
    public class VendorBankAccountRequest
    {
        public string AccountHolderName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class VendorBankAccountRequestValidator : AbstractValidator<VendorBankAccountRequest>
    {
        public VendorBankAccountRequestValidator()
        {
            RuleFor(x => x.AccountHolderName).NotEmpty().MaximumLength(150);

            RuleFor(x => x.AccountNumber)
                .NotEmpty()
                .Matches("^[0-9]{9,18}$")
                .WithMessage("Account number must be 9 to 18 digits.");

            RuleFor(x => x.IFSCCode)
                .NotEmpty()
                .Matches("^[A-Za-z]{4}0[A-Za-z0-9]{6}$")
                .WithMessage("IFSC code is not valid.");

            RuleFor(x => x.BankName).NotEmpty().MaximumLength(100);
        }
    }
}
