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

    public sealed class SettlementService : ISettlementService
    {
        private readonly ApplicationDbContext _db;
        private readonly LedgerPoster _ledger;

        public SettlementService(ApplicationDbContext db, LedgerPoster ledger)
        {
            _db = db;
            _ledger = ledger;
        }

        public Task<SettlementDto> GenerateAsync(GenerateSettlementDto dto, string adminId, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var start = dto.PeriodStart!.Value.Date;
                var end = dto.PeriodEnd!.Value.Date;
                var today = FinanceSupport.IstToday;
                if (start > end || end >= today) throw new AppException("Period must be valid and end before today.");
                if (!await _db.Vendors.AnyAsync(v => v.Id == dto.VendorId, ct)) throw new NotFoundException("Vendor not found.");

                var before = end.AddDays(1);
                var entries = await _db.VendorLedgers
                    .Where(l => l.VendorId == dto.VendorId && l.SettlementId == null
                        && l.EntryType != VendorLedgerEntryTypeEnum.SettlementDebit.ToString()
                        && ((l.BookingId == null && l.EntryDate < before)
                            || (l.BookingId != null && l.Booking!.CheckOutDate <= end
                                // stay poori ho chuki ho ya booking cancel ho
                                && (l.Booking.BookingStatus == nameof(BookingStatus.Completed)
                                    || l.Booking.BookingStatus == nameof(BookingStatus.NoShow)
                                    || l.Booking.BookingStatus == nameof(BookingStatus.Cancelled)
                                    || l.Booking.BookingStatus == nameof(BookingStatus.Confirmed))
                                // pending refund / cancellation wali booking hold par
                                && !_db.Refunds.Any(r => r.PaymentTransaction!.BookingId == l.BookingId
                                    && r.BookingCancellationId != null && r.RefundStatus != RefundStatusEnum.Success.ToString()
                                    && r.RefundStatus != RefundStatusEnum.Rejected.ToString() && r.RefundStatus != RefundStatusEnum.Cancelled.ToString())
                                && !_db.BookingCancellations.Any(c => c.BookingId == l.BookingId
                                    && (c.CancellationStatus == nameof(BookingCancellationStatus.Requested)
                                        || c.CancellationStatus == nameof(BookingCancellationStatus.UnderReview))))))
                    .ToListAsync(ct);

                var net = entries.Sum(e => e.CreditAmount - e.DebitAmount);
                if (net <= 0) throw new ConflictException("No payable amount for this period.");

                decimal Of(IEnumerable<VendorLedger> list, VendorLedgerEntryTypeEnum type) =>
                    list.Where(e => e.EntryType == type.ToString()).Sum(e => e.CreditAmount + e.DebitAmount);

                var gross = Of(entries, VendorLedgerEntryTypeEnum.BookingCredit);
                var commission = Of(entries, VendorLedgerEntryTypeEnum.CommissionDebit)
                                 - Of(entries, VendorLedgerEntryTypeEnum.CommissionReversalCredit);
                var tax = Of(entries, VendorLedgerEntryTypeEnum.CommissionTaxDebit)
                          - Of(entries, VendorLedgerEntryTypeEnum.CommissionTaxReversalCredit);
                var refunds = Of(entries, VendorLedgerEntryTypeEnum.RefundDebit);

                var settlement = new Settlements
                {
                    VendorId = dto.VendorId,
                    SettlementNumber = FinanceSupport.NewNumber("ST"),
                    SettlementPeriodStart = start,
                    SettlementPeriodEnd = end,
                    GrossAmount = gross,
                    CommissionAmount = commission,
                    TaxAmount = tax,
                    RefundAdjustment = refunds,
                    OtherAdjustment = net - (gross - commission - tax - refunds),
                    NetPayable = net,
                    CreateBy = adminId,
                    SettlementItems = entries.Where(e => e.BookingId != null).GroupBy(e => e.BookingId!.Value)
                        .Select(g => new SettlementItems
                        {
                            BookingId = g.Key,
                            GrossAmount = Of(g, VendorLedgerEntryTypeEnum.BookingCredit),
                            CommissionAmount = Of(g, VendorLedgerEntryTypeEnum.CommissionDebit)
                                               - Of(g, VendorLedgerEntryTypeEnum.CommissionReversalCredit),
                            NetAmount = g.Sum(e => e.CreditAmount - e.DebitAmount),
                            CreateBy = adminId
                        }).ToList()
                };
                foreach (var entry in entries) entry.Settlement = settlement;

                _db.Settlements.Add(settlement);
                await _db.SaveChangesAsync(ct);
                return await GetAsync(settlement.Id, null, ct);
            }, ct);

        private IQueryable<Settlements> Scoped(int? vendorId)
        {
            var query = _db.Settlements.AsNoTracking();
            return vendorId == null ? query : query.Where(s => s.VendorId == vendorId);
        }

        private static IQueryable<SettlementDto> Project(IQueryable<Settlements> query) =>
            query.Select(s => new SettlementDto(s.Id, s.SettlementNumber, s.VendorId, s.SettlementPeriodStart,
                s.SettlementPeriodEnd, s.GrossAmount, s.CommissionAmount, s.TaxAmount, s.RefundAdjustment,
                s.OtherAdjustment, s.NetPayable, s.SettlementStatus.ToEnum<SettlementStatusEnum>(), s.PaidAt, s.PayoutReference, s.Remarks));

        public Task<PagedResult<SettlementDto>> ListAsync(SettlementQuery q, int? vendorId, CancellationToken ct)
        {
            var query = Scoped(vendorId);
            if (q.Status != null) query = query.Where(s => s.SettlementStatus == q.Status.ToString());
            if (vendorId == null && q.VendorId != null) query = query.Where(s => s.VendorId == q.VendorId);
            if (q.FromDate != null) query = query.Where(s => s.SettlementPeriodEnd >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(s => s.SettlementPeriodStart <= q.ToDate.Value.Date);
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(s => s.SettlementNumber.Contains(q.Search));

            return Project(query.OrderByDescending(s => s.Id)).PageAsync(q, ct);
        }

        public async Task<SettlementDto> GetAsync(int id, int? vendorId, CancellationToken ct) =>
            await Project(Scoped(vendorId).Where(s => s.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Settlement not found.");

        public async Task<IReadOnlyList<SettlementItemDto>> ItemsAsync(int id, int? vendorId, CancellationToken ct)
        {
            await GetAsync(id, vendorId, ct);   // ownership check
            return await _db.SettlementItems.AsNoTracking().Where(i => i.SettlementId == id)
                .OrderBy(i => i.Id)
                .Select(i => new SettlementItemDto(i.Id, i.BookingId, i.Booking!.BookingNumber, i.GrossAmount,
                    i.CommissionAmount, i.NetAmount))
                .ToListAsync(ct);
        }

        public Task<SettlementDto> ApproveAsync(int id, string adminId, CancellationToken ct) =>
            ChangeAsync(id, adminId, s =>
            {
                Require(s, SettlementStatusEnum.PendingApproval);
                s.SettlementStatus = SettlementStatusEnum.Approved.ToString();
                return Task.CompletedTask;
            }, ct);

        // Bank transfer bahar hota hai; yahan sirf UTR ke saath record hota hai
        public Task<SettlementDto> MarkPaidAsync(int id, MarkPaidDto dto, string adminId, CancellationToken ct) =>
            ChangeAsync(id, adminId, s =>
            {
                Require(s, SettlementStatusEnum.Approved, SettlementStatusEnum.Processing);
                s.SettlementStatus = SettlementStatusEnum.Paid.ToString();
                s.PaidAt = DateTime.UtcNow;
                s.PayoutReference = dto.PayoutReference.Trim();

                var entry = _ledger.Add(s.VendorId, null, VendorLedgerEntryTypeEnum.SettlementDebit, s.NetPayable,
                    s.SettlementNumber, "Settlement payout");
                entry.SettlementId = s.Id;
                entry.CreateBy = adminId;
                return Task.CompletedTask;
            }, ct);

        public Task<SettlementDto> RejectAsync(int id, RejectSettlementDto dto, string adminId, CancellationToken ct) =>
            ChangeAsync(id, adminId, async s =>
            {
                Require(s, SettlementStatusEnum.PendingApproval, SettlementStatusEnum.Approved);
                s.SettlementStatus = SettlementStatusEnum.Rejected.ToString();
                s.Remarks = dto.Remarks.Trim();

                // Entries wapas agle settlement ke liye free
                var entries = await _db.VendorLedgers.Where(l => l.SettlementId == s.Id).ToListAsync(ct);
                foreach (var entry in entries) entry.SettlementId = null;
            }, ct);

        private static void Require(Settlements s, params SettlementStatusEnum[] allowed)
        {
            if (!allowed.Contains(s.SettlementStatus.ToEnum<SettlementStatusEnum>()))
                throw new ConflictException($"Not allowed when settlement is {s.SettlementStatus}.");
        }

        private Task<SettlementDto> ChangeAsync(int id, string adminId, Func<Settlements, Task> change, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var settlement = await _db.Settlements.FirstOrDefaultAsync(s => s.Id == id, ct)
                                 ?? throw new NotFoundException("Settlement not found.");
                await change(settlement);
                settlement.UpdateBy = adminId;
                await _db.SaveChangesAsync(ct);
                return await GetAsync(id, null, ct);
            }, ct);
    }
}
