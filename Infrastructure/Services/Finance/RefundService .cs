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
    public sealed class RefundService : IRefundService
    {
        private readonly ApplicationDbContext _db;
        private readonly IPaymentGateway _gateway;
        private readonly LedgerPoster _ledger;

        public RefundService(ApplicationDbContext db, IPaymentGateway gateway, LedgerPoster ledger)
        {
            _db = db;
            _gateway = gateway;
            _ledger = ledger;
        }

        private IQueryable<Refunds> Scoped(string? customerId)
        {
            var query = _db.Refunds.AsNoTracking();
            return customerId == null ? query : query.Where(r => r.PaymentTransaction!.Booking!.UserId == customerId);
        }

        private static IQueryable<RefundDto> Project(IQueryable<Refunds> query) =>
            query.Select(r => new RefundDto(r.Id, r.RefundNumber, r.PaymentTransactionId, r.PaymentTransaction!.BookingId,
                r.PaymentTransaction.Booking!.BookingNumber, r.BookingCancellationId, r.RefundAmount, r.RefundStatus.ToEnum<RefundStatusEnum>(),
                r.GatewayRefundId, r.CreateAt, r.RefundedAt));

        public Task<PagedResult<RefundDto>> ListAsync(RefundQuery q, string? customerId, CancellationToken ct)
        {
            var query = Scoped(customerId);
            if (q.Status != null) query = query.Where(r => r.RefundStatus.ToString() == q.Status.ToString());
            if (q.FromDate != null) query = query.Where(r => r.CreateAt >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(r => r.CreateAt < q.ToDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(q.Search))
                query = query.Where(r => r.RefundNumber.Contains(q.Search) ||
                                         r.PaymentTransaction!.Booking!.BookingNumber.Contains(q.Search));

            return Project(query.OrderByDescending(r => r.Id)).PageAsync(q, ct);
        }

        public async Task<RefundDto> GetAsync(int id, string? customerId, CancellationToken ct) =>
            await Project(Scoped(customerId).Where(r => r.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Refund not found.");

        // Cancellation approve hote hi pending refund rows banti hain
        public async Task CreateForCancellationAsync(int cancellationId, string userId, CancellationToken ct)
        {
            var cancellation = await _db.BookingCancellations.FirstAsync(c => c.Id == cancellationId, ct);
            if (cancellation.RefundEligibleAmount <= 0 ||
                await _db.Refunds.AnyAsync(r => r.BookingCancellationId == cancellationId, ct)) return;

            var payments = await _db.PaymentTransactions.Include(t => t.Refunds)
                .Where(t => t.BookingId == cancellation.BookingId &&
                            (t.TransactionStatus == PaymentTransactionStatusEnum.Success.ToString() ||
                             t.TransactionStatus == PaymentTransactionStatusEnum.PartiallyRefunded.ToString()))
                .OrderByDescending(t => t.Id).ToListAsync(ct);

            var remaining = cancellation.RefundEligibleAmount;

            foreach (var payment in payments)
            {
                var used = payment.Refunds
                    .Where(r =>
                        r.RefundStatus != RefundStatusEnum.Rejected.ToDbString() &&
                        r.RefundStatus != RefundStatusEnum.Cancelled.ToDbString())
                    .Sum(r => r.RefundAmount);

                var amount = Math.Min(remaining, payment.Amount - used);

                if (amount <= 0)
                    continue;

                _db.Refunds.Add(new Refunds
                {
                    PaymentTransactionId = payment.Id,
                    BookingCancellationId = cancellationId,
                    RefundNumber = FinanceSupport.NewNumber("RF"),
                    RefundAmount = amount,
                    RefundStatus = RefundStatusEnum.Pending.ToDbString(),
                    CreateBy = userId
                });

                remaining -= amount;

                if (remaining <= 0)
                    break;
            }
            await _db.SaveChangesAsync(ct);
        }

        public async Task<RefundDto> ProcessAsync(int id, string adminId, CancellationToken ct)
        {
            var refund = await _db.Refunds.AsNoTracking().Include(r => r.PaymentTransaction)
                             .FirstOrDefaultAsync(r => r.Id == id, ct)
                         ?? throw new NotFoundException("Refund not found.");
            var paymentId = refund.PaymentTransaction!.GatewayPaymentId
                            ?? throw new ConflictException("Gateway payment id is missing.");

            // Atomic claim: do admin ek saath click karein to bhi ek hi gateway call
            var claimed = await _db.Refunds
                .Where(r => r.Id == id && (r.RefundStatus == RefundStatusEnum.Pending.ToString() || r.RefundStatus == RefundStatusEnum.Failed.ToString()))
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.RefundStatus, RefundStatusEnum.Processing.ToString())
                    .SetProperty(r => r.UpdateAt, DateTime.UtcNow)
                    .SetProperty(r => r.UpdateBy, adminId), ct);
            if (claimed == 0) throw new ConflictException("Refund is already processing or completed.");

            if (refund.BookingCancellationId != null)
                await _db.BookingCancellations
                    .Where(c => c.Id == refund.BookingCancellationId &&
                                c.CancellationStatus == nameof(BookingCancellationStatus.Approved))
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.CancellationStatus,
                        nameof(BookingCancellationStatus.RefundPending)), ct);

            try
            {
                // Client disconnect ho jaye tab bhi gateway result save hona chahiye
                var result = await _gateway.RefundAsync(paymentId, FinanceSupport.ToPaise(refund.RefundAmount),
                    refund.RefundNumber, CancellationToken.None);
                await ApplyGatewayRefundAsync(id, result, CancellationToken.None);
            }
            catch (GatewayException ex) when (ex.IsDefinitive)
            {
                await SetStatusAsync(id, RefundStatusEnum.Failed, CancellationToken.None);
                throw;
            }
            // Timeout/5xx: Processing hi rehta hai, /verify se pata chalega

            return await GetAsync(id, null, ct);
        }

        public async Task<RefundDto> VerifyAsync(int id, CancellationToken ct)
        {
            var refund = await _db.Refunds.AsNoTracking().Include(r => r.PaymentTransaction)
                             .FirstOrDefaultAsync(r => r.Id == id, ct)
                         ?? throw new NotFoundException("Refund not found.");

            GatewayRefund? result = null;
            if (refund.GatewayRefundId != null)
                result = await _gateway.GetRefundAsync(refund.GatewayRefundId, ct);
            else if (refund.PaymentTransaction!.GatewayPaymentId is { } paymentId)
                result = (await _gateway.GetPaymentRefundsAsync(paymentId, ct))
                    .FirstOrDefault(r => r.RefundNumber == refund.RefundNumber || r.Receipt == refund.RefundNumber);

            if (result != null)
                await ApplyGatewayRefundAsync(id, result, ct);
            else if (refund.RefundStatus == RefundStatusEnum.Processing.ToString() && refund.UpdateAt < DateTime.UtcNow.AddMinutes(-5))
                await SetStatusAsync(id, RefundStatusEnum.Failed, ct);   // gateway tak request pahunchi hi nahi

            return await GetAsync(id, null, ct);
        }

        private Task SetStatusAsync(int id, RefundStatusEnum status, CancellationToken ct) =>
            _db.Refunds.Where(r => r.Id == id && r.RefundStatus == RefundStatusEnum.Processing.ToString())
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.RefundStatus, status.ToString())
                    .SetProperty(r => r.UpdateAt, DateTime.UtcNow), ct);

        public Task ApplyGatewayRefundAsync(int id, GatewayRefund gateway, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                // Tracker me purana status na rahe
                _db.ChangeTracker.Clear();
                var refund = await _db.Refunds
                    .Include(r => r.PaymentTransaction!).ThenInclude(t => t.Booking)
                    .Include(r => r.BookingCancellation)
                    .FirstOrDefaultAsync(r => r.Id == id, ct) ?? throw new NotFoundException("Refund not found.");

                var payment = refund.PaymentTransaction!;
                if (refund.RefundStatus == RefundStatusEnum.Success.ToString()) return false;
                if (gateway.PaymentId != payment.GatewayPaymentId ||
                    gateway.Amount != FinanceSupport.ToPaise(refund.RefundAmount))
                    throw new ConflictException("Gateway refund does not match.");

                refund.GatewayRefundId = gateway.Id;
                refund.RefundStatus = gateway.Status switch
                {
                    "processed" => RefundStatusEnum.Success.ToString(),
                    "failed" => RefundStatusEnum.Failed.ToString(),
                    _ => RefundStatusEnum.Processing.ToString()
                };

                if (refund.RefundStatus == RefundStatusEnum.Success.ToString())
                {
                    refund.RefundedAt = DateTime.UtcNow;

                    var refunded = refund.RefundAmount + await _db.Refunds
                        .Where(r => r.PaymentTransactionId == payment.Id && r.Id != id &&
                                    r.RefundStatus == RefundStatusEnum.Success.ToString())
                        .SumAsync(r => r.RefundAmount, ct);
                    payment.TransactionStatus = refunded >= payment.Amount
                        ? PaymentTransactionStatusEnum.Refunded.ToString()
                        : PaymentTransactionStatusEnum.PartiallyRefunded.ToString();

                    var booking = payment.Booking!;
                    booking.PaidAmount = Math.Max(0, booking.PaidAmount - refund.RefundAmount);

                    if (refund.BookingCancellation is { } cancellation)
                    {
                        await _ledger.PostRefundAsync(booking, refund, ct);

                        var others = await _db.Refunds.AnyAsync(r => r.BookingCancellationId == cancellation.Id &&
                            r.Id != id && r.RefundStatus != RefundStatusEnum.Success.ToString(), ct);
                        if (!others)
                        {
                            cancellation.CancellationStatus = nameof(BookingCancellationStatus.Refunded);
                            cancellation.ProcessedAt = DateTime.UtcNow;
                        }
                    }
                }

                await _db.SaveChangesAsync(ct);
                return true;
            }, ct);
    }
}
