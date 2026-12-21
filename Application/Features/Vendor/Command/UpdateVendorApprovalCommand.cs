using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using Domain.Common.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Commands
{
    // Sirf Admin (controller par role check hai)
    public record UpdateVendorApprovalCommand(int Id, string Status) : IRequest<bool>;

    public class UpdateVendorApprovalHandler : IRequestHandler<UpdateVendorApprovalCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public UpdateVendorApprovalHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(UpdateVendorApprovalCommand request, CancellationToken cancellationToken)
        {
            if (!ApprovalStatuses.All.Contains(request.Status))
                throw new AppException("Status must be Pending, Approved or Rejected.");

            var vendor = await _db.Vendors.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            vendor.ApprovalStatus = request.Status;
            vendor.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
