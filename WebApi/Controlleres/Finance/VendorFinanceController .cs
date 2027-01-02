using System.Threading;
using System.Threading.Tasks;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controlleres.Finance
{
    [Route("api/finance/vendor")]
    [Authorize(Roles = AppRoles.PropertyOwner)]
    public class VendorFinanceController : FinanceControllerBase
    {
        private readonly ILedgerService _ledger;
        private readonly ISettlementService _settlements;
        private readonly ICommissionService _commission;
        private readonly IPaymentService _payments;

        public VendorFinanceController(ILedgerService ledger, ISettlementService settlements,
            ICommissionService commission, IPaymentService payments)
        {
            _ledger = ledger;
            _settlements = settlements;
            _commission = commission;
            _payments = payments;
        }

        // Vendor id hamesha token se, request se kabhi nahi
        private Task<int> VendorIdAsync(CancellationToken ct) => _ledger.VendorIdAsync(UserId, ct);

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard(CancellationToken ct) =>
            Data(await _ledger.DashboardAsync(await VendorIdAsync(ct), ct));

        [HttpGet("ledger")]
        public async Task<IActionResult> Ledger([FromQuery] LedgerQuery q, CancellationToken ct) =>
            Paged(await _ledger.ListAsync(q, await VendorIdAsync(ct), ct), q);

        [HttpGet("ledger/{id:int}")]
        public async Task<IActionResult> LedgerEntry(int id, CancellationToken ct) =>
            Data(await _ledger.GetAsync(id, await VendorIdAsync(ct), ct));

        [HttpGet("commission")]
        public async Task<IActionResult> Commission(CancellationToken ct) =>
            Data(await _commission.CurrentAsync(await VendorIdAsync(ct), ct));

        [HttpGet("earnings")]
        public async Task<IActionResult> Earnings([FromQuery] FinanceQuery q, CancellationToken ct) =>
            Paged(await _ledger.EarningsAsync(q, await VendorIdAsync(ct), ct), q);

        [HttpGet("settlements")]
        public async Task<IActionResult> Settlements([FromQuery] SettlementQuery q, CancellationToken ct) =>
            Paged(await _settlements.ListAsync(q, await VendorIdAsync(ct), ct), q);

        [HttpGet("settlements/{id:int}")]
        public async Task<IActionResult> Settlement(int id, CancellationToken ct) =>
            Data(await _settlements.GetAsync(id, await VendorIdAsync(ct), ct));

        [HttpGet("settlements/{id:int}/items")]
        public async Task<IActionResult> Items(int id, CancellationToken ct) =>
            Data(await _settlements.ItemsAsync(id, await VendorIdAsync(ct), ct));

        [HttpGet("payments")]
        public async Task<IActionResult> Payments([FromQuery] FinanceQuery q, CancellationToken ct) =>
            Paged(await _payments.VendorPaymentsAsync(q, UserId, ct), q);
    }
}
