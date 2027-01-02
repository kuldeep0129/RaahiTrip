using System.Threading;
using System.Threading.Tasks;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Finance
{
    [Route("api/finance/admin")]
    [Authorize(Roles = AppRoles.SuperAdmin + "," + AppRoles.Admin)]
    public class AdminFinanceController : FinanceControllerBase
    {
        private readonly IPaymentService _payments;
        private readonly IRefundService _refunds;
        private readonly IInvoiceService _invoices;
        private readonly ILedgerService _ledger;
        private readonly ISettlementService _settlements;
        private readonly ICommissionService _commission;

        public AdminFinanceController(IPaymentService payments, IRefundService refunds, IInvoiceService invoices,
            ILedgerService ledger, ISettlementService settlements, ICommissionService commission)
        {
            _payments = payments;
            _refunds = refunds;
            _invoices = invoices;
            _ledger = ledger;
            _settlements = settlements;
            _commission = commission;
        }

        // ---------- Payments ----------
        [HttpGet("payments")]
        public async Task<IActionResult> Payments([FromQuery] PaymentQuery q, CancellationToken ct) =>
            Paged(await _payments.ListAsync(q, null, ct), q);

        [HttpGet("payments/{id:int}")]
        public async Task<IActionResult> Payment(int id, CancellationToken ct) =>
            Data(await _payments.GetAsync(id, null, ct));

        [HttpPost("payments/{id:int}/verify")]
        public async Task<IActionResult> VerifyPayment(int id, CancellationToken ct) =>
            Data(await _payments.ReconcileAsync(id, false, ct));

        [HttpPost("payments/{id:int}/retry-check")]
        public async Task<IActionResult> RetryCheck(int id, CancellationToken ct) =>
            Data(await _payments.ReconcileAsync(id, true, ct));

        // ---------- Refunds ----------
        [HttpGet("refunds")]
        public async Task<IActionResult> Refunds([FromQuery] RefundQuery q, CancellationToken ct) =>
            Paged(await _refunds.ListAsync(q, null, ct), q);

        [HttpGet("refunds/{id:int}")]
        public async Task<IActionResult> Refund(int id, CancellationToken ct) =>
            Data(await _refunds.GetAsync(id, null, ct));

        [HttpPost("refunds/{id:int}/process")]
        public async Task<IActionResult> ProcessRefund(int id, CancellationToken ct) =>
            Data(await _refunds.ProcessAsync(id, UserId, ct));

        [HttpPost("refunds/{id:int}/verify")]
        public async Task<IActionResult> VerifyRefund(int id, CancellationToken ct) =>
            Data(await _refunds.VerifyAsync(id, ct));

        // ---------- Invoices ----------
        [HttpGet("invoices")]
        public async Task<IActionResult> Invoices([FromQuery] FinanceQuery q, CancellationToken ct) =>
            Paged(await _invoices.ListAsync(q, null, ct), q);

        [HttpGet("invoices/{id:int}")]
        public async Task<IActionResult> Invoice(int id, CancellationToken ct) =>
            Data(await _invoices.GetAsync(id, null, ct));

        [HttpPost("invoices/booking/{bookingId:int}/generate")]
        public async Task<IActionResult> Generate(int bookingId, GenerateInvoiceDto dto, CancellationToken ct) =>
            Data(await _invoices.GenerateAsync(bookingId, dto, UserId, ct), "Invoice generated", 201);

        [HttpGet("invoices/{id:int}/download")]
        public async Task<IActionResult> Download(int id, CancellationToken ct)
        {
            var file = await _invoices.DownloadAsync(id, null, ct);
            return File(file.Content, "application/pdf", file.FileName);
        }

        // ---------- Ledger ----------
        [HttpGet("vendors/{vendorId:int}/ledger")]
        public async Task<IActionResult> VendorLedger(int vendorId, [FromQuery] LedgerQuery q, CancellationToken ct) =>
            Paged(await _ledger.ListAsync(q, vendorId, ct), q);

        [HttpPost("ledger/adjustment")]
        [Authorize(Roles = AppRoles.SuperAdmin)]
        public async Task<IActionResult> Adjust(LedgerAdjustmentDto dto, CancellationToken ct) =>
            Data(await _ledger.AdjustAsync(dto, UserId, ct), "Adjustment added", 201);

        [HttpGet("ledger/summary")]
        public async Task<IActionResult> LedgerSummary([FromQuery] FinanceQuery q, CancellationToken ct) =>
            Paged(await _ledger.SummaryAsync(q, ct), q);

        // ---------- Settlements ----------
        [HttpPost("settlements/generate")]
        public async Task<IActionResult> GenerateSettlement(GenerateSettlementDto dto, CancellationToken ct) =>
            Data(await _settlements.GenerateAsync(dto, UserId, ct), "Settlement generated", 201);

        [HttpGet("settlements")]
        public async Task<IActionResult> Settlements([FromQuery] SettlementQuery q, CancellationToken ct) =>
            Paged(await _settlements.ListAsync(q, null, ct), q);

        [HttpGet("settlements/{id:int}")]
        public async Task<IActionResult> Settlement(int id, CancellationToken ct) =>
            Data(await _settlements.GetAsync(id, null, ct));

        [HttpGet("settlements/{id:int}/items")]
        public async Task<IActionResult> SettlementItems(int id, CancellationToken ct) =>
            Data(await _settlements.ItemsAsync(id, null, ct));

        [HttpPost("settlements/{id:int}/approve")]
        public async Task<IActionResult> Approve(int id, CancellationToken ct) =>
            Data(await _settlements.ApproveAsync(id, UserId, ct));

        [HttpPost("settlements/{id:int}/mark-paid")]
        public async Task<IActionResult> MarkPaid(int id, MarkPaidDto dto, CancellationToken ct) =>
            Data(await _settlements.MarkPaidAsync(id, dto, UserId, ct));

        [HttpPost("settlements/{id:int}/reject")]
        public async Task<IActionResult> Reject(int id, RejectSettlementDto dto, CancellationToken ct) =>
            Data(await _settlements.RejectAsync(id, dto, UserId, ct));

        // ---------- Commission ----------
        [HttpGet("commission-settings")]
        public async Task<IActionResult> CommissionSettings([FromQuery] CommissionQuery q, CancellationToken ct) =>
            Paged(await _commission.SettingsAsync(q, ct), q);

        [HttpGet("commission-settings/{vendorId:int}")]
        public async Task<IActionResult> CommissionSetting(int vendorId, CancellationToken ct) =>
            Data(await _commission.CurrentAsync(vendorId, ct));

        [HttpPut("commission-settings/{vendorId:int}")]
        public async Task<IActionResult> UpdateCommission(int vendorId, UpdateCommissionDto dto, CancellationToken ct) =>
            Data(await _commission.UpdateAsync(vendorId, dto, UserId, ct), "Commission updated");

        [HttpGet("commission-transactions")]
        public async Task<IActionResult> CommissionTransactions([FromQuery] CommissionQuery q, CancellationToken ct) =>
            Paged(await _commission.TransactionsAsync(q, ct), q);

        [HttpGet("commission-transactions/{id:int}")]
        public async Task<IActionResult> CommissionTransaction(int id, CancellationToken ct) =>
            Data(await _commission.TransactionAsync(id, ct));
    }
}
