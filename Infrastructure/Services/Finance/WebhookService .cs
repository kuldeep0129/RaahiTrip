using Application.Common.Exceptions;
using Application.Interface.Services.Finance;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    public sealed class WebhookService : IWebhookService
    {
        private readonly ApplicationDbContext _db;
        private readonly IPaymentGateway _gateway;
        private readonly IPaymentService _payments;
        private readonly IRefundService _refunds;
        private readonly ILogger<WebhookService> _log;

        public WebhookService(ApplicationDbContext db, IPaymentGateway gateway, IPaymentService payments,
            IRefundService refunds, ILogger<WebhookService> log)
        {
            _db = db;
            _gateway = gateway;
            _payments = payments;
            _refunds = refunds;
            _log = log;
        }

        public async Task HandleAsync(string gatewayName, string rawBody, string signature, CancellationToken ct)
        {
            if (!gatewayName.Equals(_gateway.Name, StringComparison.OrdinalIgnoreCase))
                throw new NotFoundException("Unknown gateway.");
            if (!_gateway.VerifyWebhookSignature(rawBody, signature))
                throw new AppException("Invalid webhook signature.", 401);

            using var doc = JsonDocument.Parse(rawBody);
            var root = doc.RootElement;
            var name = root.GetProperty("event").GetString() ?? string.Empty;
            var payload = root.GetProperty("payload");

            // Apply methods idempotent hain, isliye duplicate / out-of-order events safe hain
            if (name.StartsWith("refund.", StringComparison.Ordinal))
            {
                var refund = RazorpayGateway.ToRefund(payload.GetProperty("refund").GetProperty("entity"));
                var id = await _db.Refunds.AsNoTracking()
                    .Where(r => r.GatewayRefundId == refund.Id || r.RefundNumber == refund.RefundNumber)
                    .Select(r => (int?)r.Id).FirstOrDefaultAsync(ct);

                if (id == null) _log.LogWarning("Webhook for unknown refund {RefundId}", refund.Id);
                else await _refunds.ApplyGatewayRefundAsync(id.Value, refund, ct);
            }
            else if (name is "payment.authorized" or "payment.captured" or "payment.failed" or "order.paid")
            {
                var payment = RazorpayGateway.ToPayment(payload.GetProperty("payment").GetProperty("entity"));
                var id = await _db.PaymentTransactions.AsNoTracking()
                    .Where(t => t.GatewayOrderId == payment.OrderId)
                    .Select(t => (int?)t.Id).FirstOrDefaultAsync(ct);

                if (id == null)
                {
                    _log.LogWarning("Webhook for unknown order {OrderId}", payment.OrderId);
                    return;
                }

                payment = await _gateway.EnsureCapturedAsync(payment, ct);
                await _payments.ApplyGatewayPaymentAsync(id.Value, payment, ct);
            }
        }
    }
}
