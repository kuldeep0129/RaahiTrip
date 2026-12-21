using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vendor.Commands
{
    public record DeleteVendorCommand(int Id) : IRequest<bool>;

    public class DeleteVendorHandler : IRequestHandler<DeleteVendorCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public DeleteVendorHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeleteVendorCommand request, CancellationToken cancellationToken)
        {
            var vendor = await _db.Vendors.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(vendor.userId);

            var by = _currentUser.UserId;
            vendor.IsActive = false;
            vendor.UpdateBy = by;

            // Vendor ke saath uske child records bhi soft delete (ek hi SaveChanges = ek transaction)
            var accounts = await _db.VendorBankAccounts
                .Where(x => x.UserId == vendor.userId && x.IsActive).ToListAsync(cancellationToken);
            foreach (var item in accounts) { item.IsActive = false; item.UpdateBy = by; }

            var documents = await _db.VendorDocuments
                .Where(x => x.UserId == vendor.userId && x.IsActive).ToListAsync(cancellationToken);
            foreach (var item in documents) { item.IsActive = false; item.UpdateBy = by; }

            var commissions = await _db.VendorCommissionSettings
                .Where(x => x.UserId == vendor.userId && x.IsActive).ToListAsync(cancellationToken);
            foreach (var item in commissions) { item.IsActive = false; item.UpdateBy = by; }

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
