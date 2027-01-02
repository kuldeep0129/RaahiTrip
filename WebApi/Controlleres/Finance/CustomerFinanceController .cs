using System.Threading;
using System.Threading.Tasks;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Finance
{
    [Route("api/finance/customer")]
    [Authorize(Roles = AppRoles.Customer)]
    public class CustomerFinanceController : FinanceControllerBase
    {
        private readonly IPaymentService _payments;
        private readonly IInvoiceService _invoices;
        private readonly IRefundService _refunds;

        public CustomerFinanceController(IPaymentService payments, IInvoiceService invoices, IRefundService refunds)
        {
            _payments = payments;
            _invoices = invoices;
            _refunds = refunds;
        }

        [HttpPost("payments/initiate")]
        public async Task<IActionResult> Initiate(InitiatePaymentDto dto, CancellationToken ct) =>
            Data(await _payments.InitiateAsync(dto, UserId, ct), "Payment initiated", 201);

        // Extra: Razorpay Checkout success ke baad signature verify
        [HttpPost("payments/{id:int}/confirm")]
        public async Task<IActionResult> Confirm(int id, ConfirmPaymentDto dto, CancellationToken ct) =>
            Data(await _payments.ConfirmAsync(id, dto, UserId, ct));

        [HttpGet("payments")]
        public async Task<IActionResult> Payments([FromQuery] PaymentQuery q, CancellationToken ct) =>
            Paged(await _payments.ListAsync(q, UserId, ct), q);

        [HttpGet("payments/{id:int}")]
        public async Task<IActionResult> Payment(int id, CancellationToken ct) =>
            Data(await _payments.GetAsync(id, UserId, ct));

        [HttpGet("payments/booking/{bookingId:int}")]
        public async Task<IActionResult> ByBooking(int bookingId, CancellationToken ct) =>
            Data(await _payments.ByBookingAsync(bookingId, UserId, ct));

        [HttpGet("payments/{id:int}/status")]
        public async Task<IActionResult> Status(int id, CancellationToken ct)
        {
            var p = await _payments.GetAsync(id, UserId, ct);
            return Data(new PaymentStatusDto(p.Id, p.Status, p.PaidAt));
        }

        [HttpGet("invoices")]
        public async Task<IActionResult> Invoices([FromQuery] FinanceQuery q, CancellationToken ct) =>
            Paged(await _invoices.ListAsync(q, UserId, ct), q);

        [HttpGet("invoices/{id:int}")]
        public async Task<IActionResult> Invoice(int id, CancellationToken ct) =>
            Data(await _invoices.GetAsync(id, UserId, ct));

        [HttpGet("invoices/{id:int}/download")]
        public async Task<IActionResult> Download(int id, CancellationToken ct)
        {
            var file = await _invoices.DownloadAsync(id, UserId, ct);
            return File(file.Content, "application/pdf", file.FileName);
        }

        [HttpGet("refunds")]
        public async Task<IActionResult> Refunds([FromQuery] RefundQuery q, CancellationToken ct) =>
            Paged(await _refunds.ListAsync(q, UserId, ct), q);

        [HttpGet("refunds/{id:int}")]
        public async Task<IActionResult> Refund(int id, CancellationToken ct) =>
            Data(await _refunds.GetAsync(id, UserId, ct));
    }
}
