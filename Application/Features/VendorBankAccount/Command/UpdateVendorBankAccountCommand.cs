using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Interface;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Commands
{
    public record UpdateVendorBankAccountCommand(int Id, VendorBankAccountRequest Data) : IRequest<bool>;

    public class UpdateVendorBankAccountHandler : IRequestHandler<UpdateVendorBankAccountCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IFieldEncryptor _encryptor;
        private readonly IValidator<VendorBankAccountRequest> _validator;

        public UpdateVendorBankAccountHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IFieldEncryptor encryptor, IValidator<VendorBankAccountRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _encryptor = encryptor;
            _validator = validator;
        }

        public async Task<bool> Handle(UpdateVendorBankAccountCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var account = await _db.VendorBankAccounts.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(account.UserId);

            var others = await _db.VendorBankAccounts
                .Where(x => x.UserId == account.UserId && x.Id != account.Id && x.IsActive)
                .ToListAsync(cancellationToken);

            if (others.Any(x => x.AccountNumberEncrypted != null
                                && _encryptor.Decrypt(x.AccountNumberEncrypted) == request.Data.AccountNumber))
                throw new ConflictException("This bank account is already added.");

            var ifsc = request.Data.IFSCCode.ToUpperInvariant();
            var holder = request.Data.AccountHolderName.Trim();

            var detailsChanged = account.AccountNumberEncrypted == null
                || _encryptor.Decrypt(account.AccountNumberEncrypted) != request.Data.AccountNumber
                || account.IFSCCode != ifsc
                || account.AccountHolderName != holder;

            if (detailsChanged)
            {
                account.AccountNumberEncrypted = _encryptor.Encrypt(request.Data.AccountNumber);
                account.IsVerified = false;
            }

            account.AccountHolderName = holder;
            account.IFSCCode = ifsc;
            account.BankName = request.Data.BankName.Trim();
            account.UpdateBy = _currentUser.UserId;

            // IsPrimary = false bhejne se primary nahi hatta; kisi aur account ko primary banana hota hai
            if (request.Data.IsPrimary)
            {
                foreach (var item in others) item.IsPrimaryBankName = false;
                account.IsPrimaryBankName = true;
            }

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
