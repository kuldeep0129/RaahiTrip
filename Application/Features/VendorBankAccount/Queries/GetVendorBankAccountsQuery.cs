using Application.Common.Pagination;
using Application.Dtos.Vendor;
using Application.Interface;
using Domain.Entity.Model.Vendor;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.VendorBankAccount.Queries
{
    // UserId filter sirf Admin ke kaam ka hai; vendor ko hamesha apna hi data milta hai
    public record GetVendorBankAccountsQuery(PagedRequest Request, string? UserId)
        : IRequest<PagedResponse<VendorBankAccountDto>>;

    public class GetVendorBankAccountsHandler
        : IRequestHandler<GetVendorBankAccountsQuery, PagedResponse<VendorBankAccountDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly IFieldEncryptor _encryptor;

        public GetVendorBankAccountsHandler(IApplicationDbContext db, ICurrentUser currentUser, IFieldEncryptor encryptor)
        {
            _db = db;
            _currentUser = currentUser;
            _encryptor = encryptor;
        }

        public async Task<PagedResponse<VendorBankAccountDto>> Handle(
            GetVendorBankAccountsQuery request, CancellationToken cancellationToken)
        {
            var paging = request.Request;
            var query = _db.VendorBankAccounts.AsNoTracking().Where(x => x.IsActive);

            var userId = _currentUser.IsAdmin ? request.UserId : _currentUser.UserId;
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                var search = paging.Search.Trim();
                query = query.Where(x =>
                    (x.AccountHolderName != null && x.AccountHolderName.Contains(search)) ||
                    (x.BankName != null && x.BankName.Contains(search)) ||
                    (x.IFSCCode != null && x.IFSCCode.Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            // Masking SQL mein nahi ho sakti, isliye pehle entity load karke map karte hain
            var accounts = await query
                .OrderByDescending(x => x.IsPrimaryBankName).ThenBy(x => x.Id)
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .ToListAsync(cancellationToken);

            var items = accounts.Select(x => x.ToDto(_encryptor)).ToList();

            return new PagedResponse<VendorBankAccountDto>(items, totalCount, paging.PageNumber, paging.PageSize);
        }
    }

    internal static class VendorBankAccountMapping
    {
        public static VendorBankAccountDto ToDto(this VendorBankAccounts x, IFieldEncryptor encryptor)
        {
            string? masked = null;
            if (x.AccountNumberEncrypted != null)
            {
                var number = encryptor.Decrypt(x.AccountNumberEncrypted);
                masked = "XXXXXX" + number[^4..];
            }

            return new VendorBankAccountDto
            {
                Id = x.Id,
                UserId = x.UserId,
                AccountHolderName = x.AccountHolderName,
                MaskedAccountNumber = masked,
                IFSCCode = x.IFSCCode,
                BankName = x.BankName,
                IsPrimary = x.IsPrimaryBankName ?? false,
                IsVerified = x.IsVerified ?? false,
                IsActive = x.IsActive
            };
        }
    }
}
