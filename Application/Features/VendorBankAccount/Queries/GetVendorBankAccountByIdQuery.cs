using Application.Common.Exceptions;
using Application.Common.Security;
using Application.Common.SystemMessage;
using Application.Dtos.Vendor;
using Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Queries
{
    public record GetVendorBankAccountByIdQuery(int Id) : IRequest<VendorBankAccountDto>;

    public class GetVendorBankAccountByIdHandler
        : IRequestHandler<GetVendorBankAccountByIdQuery, VendorBankAccountDto>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IFieldEncryptor _encryptor;

        public GetVendorBankAccountByIdHandler(IApplicationDbContext db, ICurrentUser currentUser, IFieldEncryptor encryptor)
        {
            _db = db;
            _currentUser = currentUser;
            _encryptor = encryptor;
        }

        public async Task<VendorBankAccountDto> Handle(
            GetVendorBankAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var account = await _db.VendorBankAccounts.AsNoTracking().FirstOrDefaultAsync(
                x => x.Id == request.Id && x.IsActive, cancellationToken)
                ?? throw new NotFoundException(AppMessages.RecordNotFound);

            _currentUser.EnsureOwnerOrAdmin(account.UserId);
            return account.ToDto(_encryptor);
        }
    }
}
