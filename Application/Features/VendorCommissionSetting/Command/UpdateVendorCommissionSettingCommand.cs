using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorCommissionSetting.Commands
{
    public record UpdateVendorCommissionSettingCommand(int Id, VendorCommissionSettingRequest Data) : IRequest<bool>;

    public class UpdateVendorCommissionSettingHandler
        : IRequestHandler<UpdateVendorCommissionSettingCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<VendorCommissionSettingRequest> _validator;

        public UpdateVendorCommissionSettingHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IValidator<VendorCommissionSettingRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateVendorCommissionSettingCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var setting = await _db.VendorCommissionSettings.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            if (setting.UserId != request.Data.UserId)
                throw new AppException("Vendor of a commission setting cannot be changed.");

            await CommissionRules.EnsureValidAsync(_db, request.Data, setting.Id, cancellationToken);

            setting.CommissionType = request.Data.CommissionType;
            setting.CommissionValue = request.Data.CommissionValue;
            setting.EffectiveFrom = request.Data.EffectiveFrom;
            setting.EffectiveTo = request.Data.EffectiveTo;
            setting.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
