
using Application.Dtos.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Domain.Entity.Model.Finance;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.Finance
{
    public sealed class LedgerPoster
    {
        private readonly ApplicationDbContext _db;
        private readonly FinanceSettings _settings;
        private readonly ILogger<LedgerPoster> _log;

        public LedgerPoster(
            ApplicationDbContext db,
            IOptions<FinanceSettings> settings,
            ILogger<LedgerPoster> log)
        {
            _db = db;
            _settings = settings.Value;
            _log = log;
        }

        public async Task PostBookingAsync(
            Bookings booking,
            CancellationToken ct)
        {
            var bookingCredit = VendorLedgerEntryTypeEnum.BookingCredit.ToDbString();

            if (await _db.VendorLedgers.AnyAsync(
                l => l.BookingId == booking.Id &&
                     l.EntryType == bookingCredit, ct))
                return;

            var today = FinanceSupport.IstToday;

            var groups = booking.BookingItems
                .Where(i => i.IsActive && i.Property?.userId != null)
                .GroupBy(i => i.Property!.userId!);

            foreach (var group in groups)
            {
                var vendor = await _db.Vendors
                    .FirstOrDefaultAsync(v => v.userId == group.Key, ct);

                if (vendor == null)
                {
                    _log.LogError(
                        "Vendor profile missing for user {UserId}, booking {BookingId}",
                        group.Key, booking.Id);
                    continue;
                }

                var gross = group.Sum(i => i.TotalAmount);
                var taxable = gross - group.Sum(i => i.TaxAmount);

                var setting = await _db.VendorCommissionSettings
                    .AsNoTracking()
                    .Where(c =>
                        c.UserId == group.Key &&
                        c.IsActive &&
                        c.CommissionType != null &&
                        c.CommissionValue != null &&
                        c.EffectiveFrom <= today &&
                        (c.EffectiveTo == null || c.EffectiveTo >= today))
                    .OrderByDescending(c => c.EffectiveFrom)
                    .FirstOrDefaultAsync(ct);

                var type = setting?.CommissionType.ToCommissionType()
                           ?? CommissionTypeEnum.Percentage;

                var rate = setting?.CommissionValue
                           ?? _settings.DefaultCommissionPercent;

                var commission = FinanceSupport.Money(
                    type == CommissionTypeEnum.Percentage
                        ? taxable * rate / 100
                        : Math.Min(rate, taxable));

                var commissionTax = FinanceSupport.Money(
                    commission * _settings.CommissionGstPercent / 100);

                Add(vendor.Id, booking.Id,
                    VendorLedgerEntryTypeEnum.BookingCredit,
                    gross, booking.BookingNumber, "Booking earning");

                Add(vendor.Id, booking.Id,
                    VendorLedgerEntryTypeEnum.CommissionDebit,
                    commission, booking.BookingNumber, "Platform commission");

                Add(vendor.Id, booking.Id,
                    VendorLedgerEntryTypeEnum.CommissionTaxDebit,
                    commissionTax, booking.BookingNumber, "GST on commission");

                _db.CommissionTransactions.Add(
                    new CommissionTransactions
                    {
                        VendorId = group.Key,
                        BookingId = booking.Id,
                        CommissionType = type.ToDbString(),
                        CommissionRate = rate,
                        CommissionAmount = commission,
                        TaxAmount = commissionTax,
                        CreateBy = "system"
                    });
            }
        }

        public async Task PostRefundAsync(
            Bookings booking,
            Refunds refund,
            CancellationToken ct)
        {
            if (booking.GrandTotal <= 0)
                return;

            var ratio = Math.Min(
                1m,
                refund.RefundAmount / booking.GrandTotal);

            var bookingCredit = VendorLedgerEntryTypeEnum.BookingCredit.ToDbString();
            var commissionDebit = VendorLedgerEntryTypeEnum.CommissionDebit.ToDbString();
            var taxDebit = VendorLedgerEntryTypeEnum.CommissionTaxDebit.ToDbString();

            var entries = await _db.VendorLedgers
                .AsNoTracking()
                .Where(l =>
                    l.BookingId == booking.Id &&
                    (l.EntryType == bookingCredit ||
                     l.EntryType == commissionDebit ||
                     l.EntryType == taxDebit))
                .ToListAsync(ct);

            foreach (var entry in entries)
            {
                var amount = FinanceSupport.Money(
                    (entry.CreditAmount + entry.DebitAmount) * ratio);

                var oldType = entry.EntryType.ToEnum<VendorLedgerEntryTypeEnum>();

                var newType = oldType switch
                {
                    VendorLedgerEntryTypeEnum.BookingCredit =>
                        VendorLedgerEntryTypeEnum.RefundDebit,

                    VendorLedgerEntryTypeEnum.CommissionDebit =>
                        VendorLedgerEntryTypeEnum.CommissionReversalCredit,

                    VendorLedgerEntryTypeEnum.CommissionTaxDebit =>
                        VendorLedgerEntryTypeEnum.CommissionTaxReversalCredit,

                    _ => throw new InvalidOperationException(
                        $"Unexpected ledger type: {entry.EntryType}")
                };

                Add(
                    entry.VendorId,
                    booking.Id,
                    newType,
                    amount,
                    refund.RefundNumber,
                    "Refund adjustment");
            }
        }

        public VendorLedger Add(
            int vendorId,
            int? bookingId,
            VendorLedgerEntryTypeEnum type,
            decimal amount,
            string reference,
            string description)
        {
            var credit =
                type is VendorLedgerEntryTypeEnum.BookingCredit
                or VendorLedgerEntryTypeEnum.AdjustmentCredit
                or VendorLedgerEntryTypeEnum.CommissionReversalCredit
                or VendorLedgerEntryTypeEnum.CommissionTaxReversalCredit;

            var entry = new VendorLedger
            {
                VendorId = vendorId,
                BookingId = bookingId,
                EntryType = type.ToDbString(),
                CreditAmount = credit ? amount : 0,
                DebitAmount = credit ? 0 : amount,
                ReferenceNumber = reference,
                Description = description,
                EntryDate = DateTime.UtcNow
            };

            _db.VendorLedgers.Add(entry);

            return entry;
        }
    }
}
