using Application.Interface;
using Domain.Entity.Model.Vendor;
using FluentValidation;
using MediatR;

namespace Application.Features.VendorCommissionSetting.Commands
{
    public record CreateVendorCommissionSettingCommand(VendorCommissionSettingRequest Data) : IRequest<int>;

    public class CreateVendorCommissionSettingHandler
        : IRequestHandler<CreateVendorCommissionSettingCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorCommissionSettingRequest> _validator;

        public CreateVendorCommissionSettingHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IValidator<VendorCommissionSettingRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<int> Handle(CreateVendorCommissionSettingCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);
            await CommissionRules.EnsureValidAsync(_db, request.Data, null, cancellationToken);

            var setting = new VendorCommissionSettings
            {
                UserId = request.Data.UserId,
                CommissionType = request.Data.CommissionType,
                CommissionValue = request.Data.CommissionValue,
                EffectiveFrom = request.Data.EffectiveFrom,
                EffectiveTo = request.Data.EffectiveTo,
                CreateBy = _currentUser.UserId,
                IsActive = true
            };

            await _db.VendorCommissionSettings.AddAsync(setting, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return setting.Id;
        }
    }
}
