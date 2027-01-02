using Application.Common.Exceptions;
using Application.Dtos.Common;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Finance;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    public sealed class LedgerService : ILedgerService
    {
        private readonly ApplicationDbContext _db;
        private readonly LedgerPoster _poster;

        public LedgerService(ApplicationDbContext db, LedgerPoster poster)
        {
            _db = db;
            _poster = poster;
        }

        public async Task<int> VendorIdAsync(string vendorUserId, CancellationToken ct) =>
            await _db.Vendors.Where(v => v.userId == vendorUserId).Select(v => (int?)v.Id).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Vendor profile not found.");

        private static IQueryable<LedgerDto> Project(IQueryable<VendorLedger> query) =>
            query.Select(l => new LedgerDto(l.Id, l.VendorId, l.BookingId, l.SettlementId, l.EntryType.ToEnum<VendorLedgerEntryTypeEnum>(),
                l.DebitAmount, l.CreditAmount, l.ReferenceNumber, l.Description, l.EntryDate));

        public async Task<PagedResult<LedgerDto>> ListAsync(LedgerQuery q, int vendorId, CancellationToken ct)
        {
            if (!await _db.Vendors.AnyAsync(v => v.Id == vendorId, ct)) throw new NotFoundException("Vendor not found.");

            var query = _db.VendorLedgers.AsNoTracking().Where(l => l.VendorId == vendorId);
            if (q.EntryType != null) query = query.Where(l => l.EntryType == q.EntryType.ToString());
            if (q.BookingId != null) query = query.Where(l => l.BookingId == q.BookingId);
            if (q.FromDate != null) query = query.Where(l => l.EntryDate >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(l => l.EntryDate < q.ToDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(l => l.ReferenceNumber.Contains(q.Search));

            return await Project(query.OrderByDescending(l => l.Id)).PageAsync(q, ct);
        }

        public async Task<LedgerDto> GetAsync(int id, int vendorId, CancellationToken ct) =>
            await Project(_db.VendorLedgers.AsNoTracking().Where(l => l.Id == id && l.VendorId == vendorId))
                .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Ledger entry not found.");

        public async Task<DashboardDto> DashboardAsync(int vendorId, CancellationToken ct)
        {
            var totals = await _db.VendorLedgers.AsNoTracking().Where(l => l.VendorId == vendorId)
                .GroupBy(l => l.EntryType)
                .Select(g => new { g.Key, Amount = g.Sum(x => x.CreditAmount + x.DebitAmount), Net = g.Sum(x => x.CreditAmount - x.DebitAmount) })
                .ToListAsync(ct);

            decimal Of(VendorLedgerEntryTypeEnum type) => totals.Where(t => t.Key == type.ToString()).Sum(t => t.Amount);

            var inSettlement = await _db.Settlements.Where(s => s.VendorId == vendorId &&
                    (s.SettlementStatus == SettlementStatusEnum.PendingApproval.ToString() ||
                     s.SettlementStatus == SettlementStatusEnum.Approved.ToString() ||
                     s.SettlementStatus == SettlementStatusEnum.Processing.ToString()))
                .SumAsync(s => s.NetPayable, ct);

            return new DashboardDto(
                Of(VendorLedgerEntryTypeEnum.BookingCredit) - Of(VendorLedgerEntryTypeEnum.RefundDebit),
                Of(VendorLedgerEntryTypeEnum.CommissionDebit) - Of(VendorLedgerEntryTypeEnum.CommissionReversalCredit),
                Of(VendorLedgerEntryTypeEnum.CommissionTaxDebit) - Of(VendorLedgerEntryTypeEnum.CommissionTaxReversalCredit),
                Of(VendorLedgerEntryTypeEnum.AdjustmentCredit) - Of(VendorLedgerEntryTypeEnum.AdjustmentDebit),
                Of(VendorLedgerEntryTypeEnum.SettlementDebit),
                totals.Sum(t => t.Net),
                inSettlement);
        }

        public async Task<PagedResult<EarningDto>> EarningsAsync(FinanceQuery q, int vendorId, CancellationToken ct)
        {
            var query = _db.VendorLedgers.AsNoTracking().Where(l => l.VendorId == vendorId && l.BookingId != null);
            if (q.FromDate != null) query = query.Where(l => l.Booking!.CheckOutDate >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(l => l.Booking!.CheckOutDate <= q.ToDate.Value.Date);
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(l => l.Booking!.BookingNumber.Contains(q.Search));

            var grouped = query.GroupBy(l => new { l.BookingId, l.Booking!.BookingNumber, l.Booking.CheckOutDate });
            var total = await grouped.LongCountAsync(ct);

            var rows = await grouped.OrderByDescending(g => g.Key.BookingId)
                .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
                .Select(g => new
                {
                    g.Key,
                    Gross = g.Sum(x => x.EntryType == VendorLedgerEntryTypeEnum.BookingCredit.ToString() ? x.CreditAmount : 0),
                    Commission = g.Sum(x => x.EntryType == VendorLedgerEntryTypeEnum.CommissionDebit.ToString() ? x.DebitAmount
                        : x.EntryType == VendorLedgerEntryTypeEnum.CommissionReversalCredit.ToString() ? -x.CreditAmount : 0),
                    Tax = g.Sum(x => x.EntryType == VendorLedgerEntryTypeEnum.CommissionTaxDebit.ToString() ? x.DebitAmount
                        : x.EntryType == VendorLedgerEntryTypeEnum.CommissionTaxReversalCredit.ToString() ? -x.CreditAmount : 0),
                    Refund = g.Sum(x => x.EntryType == VendorLedgerEntryTypeEnum.RefundDebit.ToString() ? x.DebitAmount : 0)
                })
                .ToListAsync(ct);

            return new PagedResult<EarningDto>
            {
                TotalRecords = total,
                Items = rows.Select(r => new EarningDto(r.Key.BookingId!.Value, r.Key.BookingNumber, r.Key.CheckOutDate,
                    r.Gross, r.Commission, r.Tax, r.Refund, r.Gross - r.Commission - r.Tax - r.Refund)).ToList()
            };
        }

        public Task<LedgerDto> AdjustAsync(LedgerAdjustmentDto dto, string adminId, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var type = dto.EntryType!.Value;
                if (type is not (VendorLedgerEntryTypeEnum.AdjustmentCredit or VendorLedgerEntryTypeEnum.AdjustmentDebit))
                    throw new AppException("Only AdjustmentCredit or AdjustmentDebit is allowed.");
                if (!await _db.Vendors.AnyAsync(v => v.Id == dto.VendorId, ct))
                    throw new NotFoundException("Vendor not found.");

                var reference = dto.ApprovalReference.Trim();
                if (await _db.VendorLedgers.AnyAsync(l => l.VendorId == dto.VendorId && l.ReferenceNumber == reference
                        && l.EntryType == type.ToString(), ct))
                    throw new ConflictException("This approval reference is already used.");

                var entry = _poster.Add(dto.VendorId, null, type, FinanceSupport.Money(dto.Amount), reference, dto.Description.Trim());
                entry.CreateBy = adminId;
                await _db.SaveChangesAsync(ct);
                return await GetAsync(entry.Id, dto.VendorId, ct);
            }, ct);

        public async Task<PagedResult<VendorBalanceDto>> SummaryAsync(FinanceQuery q, CancellationToken ct)
        {
            var query = _db.VendorLedgers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(l => l.Vendor!.VendorName!.Contains(q.Search));

            var grouped = query.GroupBy(l => new { l.VendorId, l.Vendor!.VendorName });
            var total = await grouped.LongCountAsync(ct);

            var rows = await grouped.OrderBy(g => g.Key.VendorId)
                .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
                .Select(g => new { g.Key, Credit = g.Sum(x => x.CreditAmount), Debit = g.Sum(x => x.DebitAmount) })
                .ToListAsync(ct);

            return new PagedResult<VendorBalanceDto>
            {
                TotalRecords = total,
                Items = rows.Select(r => new VendorBalanceDto(r.Key.VendorId, r.Key.VendorName, r.Credit, r.Debit,
                    r.Credit - r.Debit)).ToList()
            };
        }
    }
}
