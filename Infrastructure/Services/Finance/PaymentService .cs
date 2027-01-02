using Application.Common.Exceptions;
using Application.Dtos.Common;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Booking;
using Domain.Entity.Model.Finance;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    public sealed class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IPaymentGateway _gateway;
        private readonly LedgerPoster _ledger;
        private readonly FinanceSettings _settings;
        private readonly ILogger<PaymentService> _log;

        public PaymentService(ApplicationDbContext db, IPaymentGateway gateway, LedgerPoster ledger,
            IOptions<FinanceSettings> settings, ILogger<PaymentService> log)
        {
            _db = db;
            _gateway = gateway;
            _ledger = ledger;
            _settings = settings.Value;
            _log = log;
        }

        public async Task<InitiatePaymentResponseDto> InitiateAsync(InitiatePaymentDto dto, string customerId, CancellationToken ct)
        {
            var method = dto.PaymentMethod!.Value;
            var methodText = method.ToDbString();
            if (method is PaymentMethodEnum.Cash or PaymentMethodEnum.BankTransfer)
                throw new AppException("This payment method is not available online.");

            var booking = await _db.Bookings.FirstOrDefaultAsync(
                              b => b.Id == dto.BookingId && b.UserId == customerId && b.IsActive, ct)
                          ?? throw new NotFoundException("Booking not found.");

            if (!IsPayable(booking.BookingStatus))
                throw new ConflictException("Payment is not allowed for this booking status.");

            var due = booking.GrandTotal - booking.PaidAmount;
            if (due < 1) throw new ConflictException("No amount is due for this booking.");

            // Double click / page refresh par wahi order dobara do
            var since = DateTime.UtcNow.AddMinutes(-30);
            var txn = await _db.PaymentTransactions
                .Where(t => t.BookingId == booking.Id && t.Amount == due && t.PaymentMethod == method
                            && t.GatewayName == _gateway.Name && t.CreateAt > since
                            && (t.TransactionStatus == PaymentTransactionStatusEnum.Initiated.ToString()
                                || t.TransactionStatus == PaymentTransactionStatusEnum.Failed.ToString()))
                .OrderByDescending(t => t.Id).FirstOrDefaultAsync(ct);

            if (txn == null)
            {
                var number = FinanceSupport.NewNumber("TXN");
                var orderId = await _gateway.CreateOrderAsync(FinanceSupport.ToPaise(due), booking.CurrencyCode, number, ct);

                txn = new PaymentTransactions
                {
                    BookingId = booking.Id,
                    TransactionNumber = number,
                    GatewayName = _gateway.Name,
                    GatewayOrderId = orderId,
                    PaymentMethod = method,
                    Amount = due,
                    CurrencyCode = booking.CurrencyCode,
                    CreateBy = customerId
                };
                _db.PaymentTransactions.Add(txn);

                if (booking.BookingStatus != nameof(BookingStatus.PaymentPending))
                    ChangeStatus(booking, BookingStatus.PaymentPending, "Payment initiated");

                await _db.SaveChangesAsync(ct);
            }

            return new InitiatePaymentResponseDto(txn.Id, txn.TransactionNumber, _gateway.PublicKey, txn.GatewayOrderId,
                FinanceSupport.ToPaise(txn.Amount), txn.CurrencyCode, booking.BookingNumber, CreateToken(booking.BookingNumber));
        }

        public async Task<PaymentStatusDto> ConfirmAsync(int id, ConfirmPaymentDto dto, string customerId, CancellationToken ct)
        {
            var txn = await _db.PaymentTransactions.AsNoTracking()
                          .FirstOrDefaultAsync(t => t.Id == id && t.Booking!.UserId == customerId, ct)
                      ?? throw new NotFoundException("Payment not found.");

            if (txn.GatewayOrderId != dto.RazorpayOrderId ||
                !_gateway.VerifyCheckoutSignature(txn.GatewayOrderId, dto.RazorpayPaymentId, dto.RazorpaySignature))
                throw new AppException("Payment signature verification failed.");

            var payment = await CaptureIfNeededAsync(await _gateway.GetPaymentAsync(dto.RazorpayPaymentId, ct), ct);
            await ApplyGatewayPaymentAsync(id, payment, ct);
            return await StatusAsync(id, ct);
        }

        public async Task<PaymentStatusDto> ReconcileAsync(int id, bool onlyOpen, CancellationToken ct)
        {
            var txn = await _db.PaymentTransactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
                      ?? throw new NotFoundException("Payment not found.");

            if (onlyOpen && txn.TransactionStatus.IsPaid())
                throw new ConflictException("Payment is already settled. Use verify instead.");

            var payments = await _gateway.GetOrderPaymentsAsync(txn.GatewayOrderId, ct);
            var best = payments.FirstOrDefault(p => p.Status is "captured" or "refunded")
                       ?? payments.FirstOrDefault(p => p.Status == "authorized")
                       ?? payments.FirstOrDefault();

            if (best != null)
                await ApplyGatewayPaymentAsync(id, await CaptureIfNeededAsync(best, ct), ct);

            return await StatusAsync(id, ct);
        }

        private Task<GatewayPayment> CaptureIfNeededAsync(GatewayPayment p, CancellationToken ct) =>
            _gateway.EnsureCapturedAsync(p, ct);

        // Webhook, confirm aur verify teeno isi se guzarte hain. Baar-baar call karna safe hai.
        public Task ApplyGatewayPaymentAsync(int id, GatewayPayment payment, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var txn = await _db.PaymentTransactions
                    .Include(t => t.Booking!).ThenInclude(b => b.BookingItems).ThenInclude(i => i.Property)
                    .FirstOrDefaultAsync(t => t.Id == id, ct) ?? throw new NotFoundException("Payment not found.");

                if (txn.TransactionStatus.IsPaid()) return false;
                if (payment.OrderId != txn.GatewayOrderId) throw new ConflictException("Order mismatch.");

                txn.GatewayPaymentId = payment.Id;
                txn.GatewayResponse = payment.Raw;

                if (payment.Status == "failed") txn.TransactionStatus = PaymentTransactionStatusEnum.Failed.ToString();
                else if (payment.Status == "authorized") txn.TransactionStatus = PaymentTransactionStatusEnum.Authorized.ToString();
                else if (payment.Status is "captured" or "refunded")
                {
                    if (payment.Amount != FinanceSupport.ToPaise(txn.Amount) || payment.Currency != txn.CurrencyCode)
                    {
                        _log.LogCritical("Amount mismatch for payment {Id} ({GatewayId})", id, payment.Id);
                        throw new ConflictException("Paid amount does not match.");
                    }
                    await MarkSuccessAsync(txn, payment.Method, ct);
                }
                else txn.TransactionStatus = PaymentTransactionStatusEnum.Pending.ToString();

                await _db.SaveChangesAsync(ct);
                return true;
            }, ct);

        private async Task MarkSuccessAsync(PaymentTransactions txn, string? method, CancellationToken ct)
        {
            var booking = txn.Booking!;
            txn.TransactionStatus = PaymentTransactionStatusEnum.Success.ToString();
            txn.PaidAt = DateTime.UtcNow;
            txn.PaymentMethod = method switch
            {
                "upi" => PaymentMethodEnum.UPI,
                "card" => PaymentMethodEnum.Card,
                "netbanking" => PaymentMethodEnum.NetBanking,
                "wallet" => PaymentMethodEnum.Wallet,
                _ => txn.PaymentMethod
            };
            booking.PaidAmount += txn.Amount;

            var dead = booking.BookingStatus is nameof(BookingStatus.Cancelled)
                or nameof(BookingStatus.Expired) or nameof(BookingStatus.Failed);

            // Cancelled booking par late payment, ya double payment: extra paisa auto refund queue me
            var excess = dead ? txn.Amount : Math.Min(txn.Amount, Math.Max(0, booking.PaidAmount - booking.GrandTotal));
            if (excess > 0)
            {
                _db.Refunds.Add(new Refunds
                {
                    PaymentTransactionId = txn.Id,
                    RefundNumber = FinanceSupport.NewNumber("RF"),
                    RefundAmount = excess,
                    CreateBy = "system"
                });
            }

            if (!dead && IsPayable(booking.BookingStatus) && booking.PaidAmount >= booking.GrandTotal)
            {
                ChangeStatus(booking, BookingStatus.Confirmed, "Payment received");
                booking.ConfirmedAt = DateTime.UtcNow;
                foreach (var item in booking.BookingItems.Where(i => i.IsActive))
                    item.ItemStatus = nameof(BookingItemStatus.Confirmed);

                await _ledger.PostBookingAsync(booking, ct);
            }
        }

        private static bool IsPayable(string status) => status is nameof(BookingStatus.Pending)
            or nameof(BookingStatus.PaymentPending) or nameof(BookingStatus.OnHold);

        private void ChangeStatus(Bookings booking, BookingStatus next, string remarks)
        {
            _db.BookingStatusHistories.Add(new BookingStatusHistory
            {
                BookingId = booking.Id,
                OldStatus = booking.BookingStatus,
                NewStatus = next.ToString(),
                ChangedBy = booking.UserId,
                ChangedAt = DateTime.UtcNow,
                Remarks = remarks
            });
            booking.BookingStatus = next.ToString();
        }

        private async Task<PaymentStatusDto> StatusAsync(int id, CancellationToken ct)
        {
            var txn = await _db.PaymentTransactions
          .AsNoTracking()
          .FirstOrDefaultAsync(t => t.Id == id, ct)
          ?? throw new NotFoundException("Payment not found.");

            return new PaymentStatusDto(
                txn.Id,
                txn.TransactionStatus.ToEnum<PaymentTransactionStatusEnum>(),
                txn.PaidAt);
        }

        private IQueryable<PaymentTransactions> Scoped(string? customerId)
        {
            var query = _db.PaymentTransactions.AsNoTracking();
            return customerId == null ? query : query.Where(t => t.Booking!.UserId == customerId);
        }

        private static IQueryable<PaymentDto> Project(IQueryable<PaymentTransactions> query) =>
            query.Select(t => new PaymentDto(t.Id, t.BookingId, t.Booking!.BookingNumber, t.TransactionNumber,
                t.GatewayName, t.GatewayOrderId, t.GatewayPaymentId, t.PaymentMethod, t.Amount, t.CurrencyCode,
                t.TransactionStatus.ToEnum<PaymentTransactionStatusEnum>(), t.CreateAt, t.PaidAt));

        public Task<PagedResult<PaymentDto>> ListAsync(PaymentQuery q, string? customerId, CancellationToken ct)
        {
            var query = Scoped(customerId);
            if (q.Status != null) query = query.Where(t => t.TransactionStatus == q.Status.ToString());
            if (q.Method != null) query = query.Where(t => t.PaymentMethod == q.Method);
            if (q.BookingId != null) query = query.Where(t => t.BookingId == q.BookingId);
            if (q.FromDate != null) query = query.Where(t => t.CreateAt >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(t => t.CreateAt < q.ToDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(q.Search))
                query = query.Where(t => t.TransactionNumber.Contains(q.Search) || t.Booking!.BookingNumber.Contains(q.Search));

            return Project(query.OrderByDescending(t => t.Id)).PageAsync(q, ct);
        }

        public async Task<PaymentDto> GetAsync(int id, string? customerId, CancellationToken ct) =>
            await Project(Scoped(customerId).Where(t => t.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Payment not found.");

        public async Task<IReadOnlyList<PaymentDto>> ByBookingAsync(int bookingId, string customerId, CancellationToken ct)
        {
            if (!await _db.Bookings.AnyAsync(b => b.Id == bookingId && b.UserId == customerId, ct))
                throw new NotFoundException("Booking not found.");

            return await Project(Scoped(customerId).Where(t => t.BookingId == bookingId)
                .OrderByDescending(t => t.Id)).ToListAsync(ct);
        }

        public async Task<PagedResult<VendorPaymentDto>> VendorPaymentsAsync(FinanceQuery q, string vendorUserId, CancellationToken ct)
        {
            var query = _db.PaymentTransactions.AsNoTracking()
                .Where(t => t.Booking!.BookingItems.Any(i => i.IsActive && i.Property!.userId == vendorUserId));

            if (q.FromDate != null) query = query.Where(t => t.CreateAt >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(t => t.CreateAt < q.ToDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(t => t.Booking!.BookingNumber.Contains(q.Search));

            // Vendor ko gateway ids / customer details nahi dikhte
            return await query.OrderByDescending(t => t.Id)
                .Select(t => new VendorPaymentDto(t.BookingId, t.Booking!.BookingNumber,
                    t.Booking.BookingItems.Where(i => i.IsActive && i.Property!.userId == vendorUserId).Sum(i => i.TotalAmount),
                   t.TransactionStatus.ToEnum<PaymentTransactionStatusEnum>(), t.PaidAt))
                .PageAsync(q, ct);
        }

        public IReadOnlyList<PaymentMethodDto> Methods() =>
            new[] { PaymentMethodEnum.UPI, PaymentMethodEnum.Card, PaymentMethodEnum.NetBanking, PaymentMethodEnum.Wallet }
                .Select(m => new PaymentMethodDto(m, m.ToString())).ToList();

        public async Task<BookingPaymentSummaryDto> SummaryAsync(string bookingNumber, string? accessToken, string? userId, CancellationToken ct)
        {
            var booking = await _db.Bookings.AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookingNumber == bookingNumber && b.IsActive, ct);

            // Galat token aur galat booking dono par same 404
            if (booking == null || (booking.UserId != userId && !IsValidToken(booking.BookingNumber, accessToken)))
                throw new NotFoundException("Booking not found.");

            var last = await _db.PaymentTransactions.AsNoTracking().Where(t => t.BookingId == booking.Id)
                .OrderByDescending(t => t.Id).Select(t => (PaymentTransactionStatusEnum?)t.TransactionStatus.ToEnum<PaymentTransactionStatusEnum>())
                .FirstOrDefaultAsync(ct);

            return new BookingPaymentSummaryDto(booking.BookingNumber, booking.BookingStatus, booking.CurrencyCode,
                booking.GrandTotal, booking.PaidAmount, Math.Max(0, booking.GrandTotal - booking.PaidAmount), last);
        }

        private string CreateToken(string bookingNumber)
        {
            var expiry = DateTimeOffset.UtcNow.AddHours(_settings.SummaryTokenHours).ToUnixTimeSeconds();
            return $"{expiry}.{Sign(bookingNumber, expiry)}";
        }

        private bool IsValidToken(string bookingNumber, string? token)
        {
            var parts = token?.Split('.');
            return parts is { Length: 2 } && long.TryParse(parts[0], out var expiry)
                   && expiry > DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                   && CryptographicOperations.FixedTimeEquals(
                       Encoding.UTF8.GetBytes(Sign(bookingNumber, expiry)), Encoding.UTF8.GetBytes(parts[1]));
        }

        private string Sign(string bookingNumber, long expiry) => Convert.ToHexString(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(_settings.SummaryTokenSecret), Encoding.UTF8.GetBytes($"{bookingNumber}|{expiry}")));
    }
}
