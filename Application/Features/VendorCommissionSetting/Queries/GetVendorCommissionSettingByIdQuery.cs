using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorCommissionSetting.Queries
{
    public record GetVendorCommissionSettingByIdQuery(int Id) : IRequest<VendorCommissionSettingDto>;

    public class GetVendorCommissionSettingByIdHandler
        : IRequestHandler<GetVendorCommissionSettingByIdQuery, VendorCommissionSettingDto>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorCommissionSettingByIdHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<VendorCommissionSettingDto> Handle(
            GetVendorCommissionSettingByIdQuery request, CancellationToken cancellationToken)
        {
            var setting = await _db.VendorCommissionSettings
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
                .Select(x => new VendorCommissionSettingDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    CommissionType = x.CommissionType,
                    CommissionValue = x.CommissionValue,
                    EffectiveFrom = x.EffectiveFrom,
                    EffectiveTo = x.EffectiveTo,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(setting.UserId);
            return setting;
        }
    }
}
