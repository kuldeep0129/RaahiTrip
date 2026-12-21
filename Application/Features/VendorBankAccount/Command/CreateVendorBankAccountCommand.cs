using Application.Common.Exceptions;
using Application.Interface;
using Domain.Entity.Model.Vendor;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Commands
{
    public record CreateVendorBankAccountCommand(VendorBankAccountRequest Data) : IRequest<int>;

    public class CreateVendorBankAccountHandler : IRequestHandler<CreateVendorBankAccountCommand, int>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IFieldEncryptor _encryptor;
        private readonly IValidator<VendorBankAccountRequest> _validator;

        public CreateVendorBankAccountHandler(IApplicationDbContext db, ICurrentUser currentUser,
            IFieldEncryptor encryptor, IValidator<VendorBankAccountRequest> validator)
        {
            _db = db;
            _currentUser = currentUser;
            _encryptor = encryptor;
            _validator = validator;
        }

        public async Task<int> Handle(CreateVendorBankAccountCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request.Data, cancellationToken);

            var userId = _currentUser.UserId;

            if (!await _db.Vendors.AnyAsync(x => x.userId == userId && x.IsActive, cancellationToken))
                throw new AppException("Create your vendor profile first.");

            var existing = await _db.VendorBankAccounts
                .Where(x => x.UserId == userId && x.IsActive)
                .ToListAsync(cancellationToken);

            // Encrypted value har baar alag hota hai, isliye duplicate check decrypt karke
            if (existing.Any(x => x.AccountNumberEncrypted != null
                                  && _encryptor.Decrypt(x.AccountNumberEncrypted) == request.Data.AccountNumber))
                throw new ConflictException("This bank account is already added.");

            var isPrimary = request.Data.IsPrimary || existing.Count == 0;

            if (isPrimary)
                foreach (var item in existing) item.IsPrimaryBankName = false;

            var account = new VendorBankAccounts
            {
                UserId = userId,
                AccountHolderName = request.Data.AccountHolderName.Trim(),
                AccountNumberEncrypted = _encryptor.Encrypt(request.Data.AccountNumber),
                IFSCCode = request.Data.IFSCCode.ToUpperInvariant(),
                BankName = request.Data.BankName.Trim(),
                IsPrimaryBankName = isPrimary,
                IsVerified = false,
                IsActive = true
            };

            await _db.VendorBankAccounts.AddAsync(account, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return account.Id;
        }
    }
}
