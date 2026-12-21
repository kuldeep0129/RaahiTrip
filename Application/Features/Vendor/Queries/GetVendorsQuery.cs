using Application.Common.Pagination;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Queries
{
    public record GetVendorsQuery(PagedRequest Request, string? ApprovalStatus)
        : IRequest<PagedResponse<VendorDto>>;

    public class GetVendorsHandler : IRequestHandler<GetVendorsQuery, PagedResponse<VendorDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorsHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<PagedResponse<VendorDto>> Handle(GetVendorsQuery request, CancellationToken cancellationToken)
        {
            var paging = request.Request;
            var query = _db.Vendors.AsNoTracking().Where(x => x.IsActive);

            if (!_currentUser.IsAdmin)
            {
                var userId = _currentUser.UserId;
                query = query.Where(x => x.userId == userId);
            }

            if (!string.IsNullOrWhiteSpace(request.ApprovalStatus))
                query = query.Where(x => x.ApprovalStatus == request.ApprovalStatus);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.VendorName != null && x.VendorName.Contains(search)) ||
                    (x.VendorCode != null && x.VendorCode.Contains(search)) ||
                    (x.GSTNumber != null && x.GSTNumber.Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.VendorName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .Select(x => new VendorDto
                {
                    Id = x.Id,
                    UserId = x.userId,
                    VendorCode = x.VendorCode,
                    VendorName = x.VendorName,
                    BusinessType = x.BusinessType,
                    GSTNumber = x.GSTNumber,
                    ApprovalStatus = x.ApprovalStatus,
                    BusinessAddress = x.BusinessAddress,
                    IsActive = x.IsActive,
                    CreateAt = x.CreateAt
                })
                .ToListAsync(cancellationToken);

            return new PagedResponse<VendorDto>(items, totalCount, paging.PageNumber, paging.PageSize);
        }
    }
}
