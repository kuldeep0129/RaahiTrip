using Domain.Common.Constants;
using FluentValidation;

namespace Application.Features.VendorCommissionSetting.Commands
{
    public class VendorCommissionSettingRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string CommissionType { get; set; } = string.Empty;
        public decimal CommissionValue { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    public class VendorCommissionSettingRequestValidator : AbstractValidator<VendorCommissionSettingRequest>
    {
        public VendorCommissionSettingRequestValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();

            RuleFor(x => x.CommissionType)
                .Must(x => CommissionTypes.All.Contains(x))
                .WithMessage("Commission type must be Percentage or Fixed.");

            RuleFor(x => x.CommissionValue).GreaterThan(0);

            RuleFor(x => x.CommissionValue)
                .LessThanOrEqualTo(100)
                .When(x => x.CommissionType == CommissionTypes.Percentage);

            RuleFor(x => x.EffectiveFrom).NotEmpty();

            RuleFor(x => x.EffectiveTo)
                .Must((request, to) => to == null || to > request.EffectiveFrom)
                .WithMessage("EffectiveTo must be after EffectiveFrom.");
        }
    }
}
