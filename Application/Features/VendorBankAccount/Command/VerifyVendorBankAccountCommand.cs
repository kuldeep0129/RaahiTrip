using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Commands
{
    // Sirf Admin
    public record VerifyVendorBankAccountCommand(int Id, bool IsVerified) : IRequest<bool>;

    public class VerifyVendorBankAccountHandler : IRequestHandler<VerifyVendorBankAccountCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public VerifyVendorBankAccountHandler(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(VerifyVendorBankAccountCommand request, CancellationToken cancellationToken)
        {
            var account = await _db.VendorBankAccounts.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            account.IsVerified = request.IsVerified;
            account.UpdateBy = _currentUser.UserId;

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
