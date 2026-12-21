using Application.Common.Exceptions;
using Application.Interface;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorCommissionSetting.Commands
{
    internal static class CommissionRules
    {
        // Ek vendor par ek date par sirf ek commission lagna chahiye. EffectiveTo exclusive hai.
        public static async Task EnsureValidAsync(IApplicationDbContext db,
            VendorCommissionSettingRequest data, int? excludeId, CancellationToken ct)
        {
            if (!await db.Vendors.AnyAsync(x => x.userId == data.UserId && x.IsActive, ct))
                throw new AppException("Selected vendor does not exist or is inactive.");

            var overlaps = await db.VendorCommissionSettings.AnyAsync(x =>
                x.IsActive
                && x.UserId == data.UserId
                && (excludeId == null || x.Id != excludeId)
                && (x.EffectiveTo == null || data.EffectiveFrom < x.EffectiveTo)
                && (data.EffectiveTo == null || x.EffectiveFrom < data.EffectiveTo), ct);

            if (overlaps)
                throw new ConflictException("Another commission setting already covers this period.");
        }
    }
}
