using Application.Common.Pagination;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorCommissionSetting.Queries
{
    public record GetVendorCommissionSettingsQuery(PagedRequest Request, string? UserId)
        : IRequest<PagedResponse<VendorCommissionSettingDto>>;

    public class GetVendorCommissionSettingsHandler
        : IRequestHandler<GetVendorCommissionSettingsQuery, PagedResponse<VendorCommissionSettingDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorCommissionSettingsHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<PagedResponse<VendorCommissionSettingDto>> Handle(
            GetVendorCommissionSettingsQuery request, CancellationToken cancellationToken)
        {
            var paging = request.Request;
            var query = _db.VendorCommissionSettings.AsNoTracking().Where(x => x.IsActive);

            var userId = _currentUser.IsAdmin ? request.UserId : _currentUser.UserId;
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x => x.CommissionType != null && x.CommissionType.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.EffectiveFrom).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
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
                .ToListAsync(cancellationToken);

            return new PagedResponse<VendorCommissionSettingDto>(items, totalCount, paging.PageNumber, paging.PageSize);
        }
    }
}
