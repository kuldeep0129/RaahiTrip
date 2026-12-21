using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Queries
{
    public record GetVendorByIdQuery(int Id) : IRequest<VendorDto>;

    public class GetVendorByIdHandler : IRequestHandler<GetVendorByIdQuery, VendorDto>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public GetVendorByIdHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<VendorDto> Handle(GetVendorByIdQuery request, CancellationToken cancellationToken)
        {
            var vendor = await _db.Vendors
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive)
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
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(vendor.UserId);
            return vendor;
        }
    }
}
