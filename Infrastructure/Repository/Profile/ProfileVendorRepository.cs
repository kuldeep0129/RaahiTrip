using Application.Dtos.Common;
using Application.Dtos.Profile;
using Application.Interface.Repository.Profile;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Model.Vendor;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Profile
{
    public class ProfileVendorRepository : IProfileVendorRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfileVendorRepository(ApplicationDbContext context) => _context = context;

        public Task<Vendors?> GetByIdVendorAsync(int id, CancellationToken ct = default) =>
            _context.Vendors.Include(x => x.user).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<Vendors?> GetByUserIdVendorAsync(string userId, CancellationToken ct = default) =>
            _context.Vendors.Include(x => x.user).FirstOrDefaultAsync(x => x.userId == userId, ct);

        public async Task<PagedResult<Vendors>> GetListVendorAsync(PaginationRequestDto dto, string? search, CancellationToken ct = default)
        {
            IQueryable<Vendors> query = _context.Vendors.AsNoTracking().Include(x => x.user);

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    (x.VendorName != null && x.VendorName.Contains(term)) ||
                    (x.VendorCode != null && x.VendorCode.Contains(term)) ||
                    (x.MobileNo != null && x.MobileNo.Contains(term)) ||
                    (x.user != null && x.user.Email != null && x.user.Email.Contains(term)));
            }

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(x => x.Id)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<Vendors> { Items = items, TotalRecords = total };
        }



        #region VendorDocument
        public Task<VendorDocuments?> GetByIdVendorDocumentAsync(int id, CancellationToken ct = default) =>
            _context.VendorDocuments.FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<VendorDocuments?> GetReusableVendorDocumentAsync(string userId, string documentType, CancellationToken ct = default) =>
            await _context.VendorDocuments.FirstOrDefaultAsync(x => x.UserId == userId && x.DocumentType == documentType, ct)
            ?? await _context.VendorDocuments.FirstOrDefaultAsync(x => x.UserId == userId && x.FilePath == null, ct);

        public async Task CreateVendorDocumentAsync(VendorDocuments document, CancellationToken ct = default) =>
            await _context.VendorDocuments.AddAsync(document, ct);

        public Task<PagedResult<VendorDocuments>> GetListVendorDocumentAsync(PaginationRequestDto dto, string? userId, string? verificationStatus, CancellationToken ct = default)
        {
            var query = _context.VendorDocuments.AsNoTracking().Where(x => x.FilePath != null);
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);
            if (!string.IsNullOrWhiteSpace(verificationStatus))
                query = query.Where(x => x.VerificationStatus == verificationStatus.Trim());

            return PageAsync(query, dto, x => x.Id, ct);
        }
        #endregion

        #region VendorBankAccount
        public Task<VendorBankAccounts?> GetByIdVendorBankAccountAsync(int id, CancellationToken ct = default) =>
            _context.VendorBankAccounts.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<List<VendorBankAccounts>> GetByUserIdVendorBankAccountAsync(string userId, CancellationToken ct = default) =>
            _context.VendorBankAccounts.Where(x => x.UserId == userId).ToListAsync(ct);

        public async Task CreateVendorBankAccountAsync(VendorBankAccounts account, CancellationToken ct = default) =>
            await _context.VendorBankAccounts.AddAsync(account, ct);

        public Task<PagedResult<VendorBankAccounts>> GetListVendorBankAccountAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default)
        {
            var query = _context.VendorBankAccounts.AsNoTracking().Where(x => x.AccountNumberEncrypted != null);
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            return PageAsync(query, dto, x => x.Id, ct);
        }

        #region VendorBankDetailsApproval

        public async Task<PagedResult<GetVendorApproveBankDetialsDto>>GetPendingVendorBankDetailsAsync(PaginationRequestDto dto, CancellationToken ct = default)
        {
            var query =
                from bank in _context.VendorBankAccounts.AsNoTracking()
                join vendor in _context.Vendors.AsNoTracking()
                    on bank.UserId equals vendor.userId
                where bank.IsActive && bank.IsVerified == false
                select new GetVendorApproveBankDetialsDto
                {
                    Id = bank.Id,
                    VendorName = vendor.VendorName,
                    Email = vendor.user != null ? vendor.user.Email : null,
                    BankName = bank.BankName,
                    BankNumber = bank.AccountNumberEncrypted,
                    BankHolderName = bank.AccountHolderName,
                    IFSCCode = bank.IFSCCode,
                    CreateAt = bank.CreateAt
                };

            var total = await query.LongCountAsync(ct);

            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize,int.MaxValue);

            var items = await query.OrderByDescending(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<GetVendorApproveBankDetialsDto>
            {
                Items = items,
                TotalRecords = total
            };
        }

        public Task<VendorBankAccounts?> GetPendingVendorBankDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            return _context.VendorBankAccounts.FirstOrDefaultAsync(x => x.Id == id && x.IsActive && x.IsVerified == false, ct);
        }

        #endregion
        #endregion

        #region VendorCommission
        public Task<VendorCommissionSettings?> GetByIdVendorCommissionAsync(int id, CancellationToken ct = default) =>
            _context.VendorCommissionSettings.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<VendorCommissionSettings?> GetBlankVendorCommissionAsync(string userId, CancellationToken ct = default) =>
            _context.VendorCommissionSettings.FirstOrDefaultAsync(x => x.UserId == userId && x.CommissionType == null, ct);

        public Task<bool> HasOverlapVendorCommissionAsync(string userId, int excludeId, DateTime from, DateTime? to, CancellationToken ct = default) =>
            _context.VendorCommissionSettings.AnyAsync(x =>
                x.UserId == userId && x.Id != excludeId && x.IsActive && x.EffectiveFrom != null &&
                (to == null || x.EffectiveFrom <= to) &&
                (x.EffectiveTo == null || x.EffectiveTo >= from), ct);

        public async Task CreateVendorCommissionAsync(VendorCommissionSettings commission, CancellationToken ct = default) =>
            await _context.VendorCommissionSettings.AddAsync(commission, ct);

        public Task<PagedResult<VendorCommissionSettings>> GetListVendorCommissionAsync(PaginationRequestDto dto, string? userId, CancellationToken ct = default)
        {
            var query = _context.VendorCommissionSettings.AsNoTracking().Where(x => x.CommissionType != null);
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(x => x.UserId == userId);

            return PageAsync(query, dto, x => x.Id, ct);
        }
        #endregion

        private static async Task<PagedResult<T>> PageAsync<T>(IQueryable<T> query, PaginationRequestDto dto,
            Expression<Func<T, int>> orderBy, CancellationToken ct) where T : BaseDbModel
        {
            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(orderBy)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<T> { Items = items, TotalRecords = total };
        }

        #region VendorDocumentApproval

        public async Task<PagedResult<GetVendorApproveDocumentDto>>  GetPendingVendorDocumentsAsync(PaginationRequestDto dto,  CancellationToken ct = default)
        {
            var query =   from document in _context.VendorDocuments.AsNoTracking()
                join vendor in _context.Vendors.AsNoTracking()
                    on document.UserId equals vendor.userId
                where document.IsActive
                    && document.FilePath != null
                    && document.VerificationStatus == ApprovalStatusType.Pending.ToString()
                select new GetVendorApproveDocumentDto
                {
                    Id = document.Id,
                    VendorName = vendor.VendorName,
                    Email = vendor.user != null ? vendor.user.Email : null,
                    DocumentType = document.DocumentType,
                    DocumentImage = document.FilePath,
                    CreateAt = document.CreateAt
                };

            var total = await query.LongCountAsync(ct);

            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);

            var items = await query.OrderByDescending(x => x.Id).Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<GetVendorApproveDocumentDto>
            {
                Items = items,
                TotalRecords = total
            };
        }

        public Task<VendorDocuments?> GetPendingVendorDocumentByIdAsync(int id, CancellationToken ct = default)
        {
            return _context.VendorDocuments.FirstOrDefaultAsync(x => x.Id == id && x.IsActive && x.FilePath != null && x.VerificationStatus == ApprovalStatusType.Pending.ToString(), ct);
        }

        #endregion
    }
}
