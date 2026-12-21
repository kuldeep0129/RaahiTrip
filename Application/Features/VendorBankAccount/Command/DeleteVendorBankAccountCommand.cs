using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Commands
{
    public record DeleteVendorBankAccountCommand(int Id) : IRequest<bool>;

    public class DeleteVendorBankAccountHandler : IRequestHandler<DeleteVendorBankAccountCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public DeleteVendorBankAccountHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(DeleteVendorBankAccountCommand request, CancellationToken cancellationToken)
        {
            var account = await _db.VendorBankAccounts.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(account.UserId);

            if (account.IsPrimaryBankName == true && await _db.VendorBankAccounts.AnyAsync(
                    x => x.UserId == account.UserId && x.Id != account.Id && x.IsActive, cancellationToken))
                throw new ConflictException("Set another account as primary before deleting this one.");

            account.IsActive = false;
            account.IsPrimaryBankName = false;
            account.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
