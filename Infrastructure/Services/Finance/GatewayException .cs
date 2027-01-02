using Application.Common.Exceptions;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    public sealed class GatewayException : AppException
    {
        public bool IsDefinitive { get; }
        public GatewayException(string message, bool definitive) : base(message, definitive ? 400 : 502)
            => IsDefinitive = definitive;
    }

    public sealed class RazorpayGateway : IPaymentGateway
    {
        private readonly HttpClient _http;
        private readonly RazorpaySettings _s;
        private readonly ILogger<RazorpayGateway> _log;

        public RazorpayGateway(HttpClient http, IOptions<RazorpaySettings> options, ILogger<RazorpayGateway> log)
        {
            _http = http;
            _s = options.Value;
            _log = log;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_s.KeyId}:{_s.KeySecret}")));
        }

        public string Name => "Razorpay";
        public string PublicKey => _s.KeyId;

        public async Task<string> CreateOrderAsync(long paise, string currency, string receipt, CancellationToken ct)
        {
            var json = await SendAsync(HttpMethod.Post, "orders", new { amount = paise, currency, receipt }, null, ct);
            return json.GetProperty("id").GetString()!;
        }

        public async Task<GatewayPayment> GetPaymentAsync(string paymentId, CancellationToken ct) =>
            ToPayment(await SendAsync(HttpMethod.Get, $"payments/{Safe(paymentId)}", null, null, ct));

        public async Task<IReadOnlyList<GatewayPayment>> GetOrderPaymentsAsync(string orderId, CancellationToken ct)
        {
            var json = await SendAsync(HttpMethod.Get, $"orders/{Safe(orderId)}/payments", null, null, ct);
            return json.GetProperty("items").EnumerateArray().Select(ToPayment).ToList();
        }

        public async Task<GatewayPayment> CaptureAsync(string paymentId, long paise, string currency, CancellationToken ct) =>
            ToPayment(await SendAsync(HttpMethod.Post, $"payments/{Safe(paymentId)}/capture",
                new { amount = paise, currency }, null, ct));

        public async Task<GatewayRefund> RefundAsync(string paymentId, long paise, string refundNumber, CancellationToken ct) =>
            ToRefund(await SendAsync(HttpMethod.Post, $"payments/{Safe(paymentId)}/refund",
                new { amount = paise, receipt = refundNumber, notes = new { refund_number = refundNumber } },
                refundNumber, ct));

        public async Task<GatewayRefund> GetRefundAsync(string refundId, CancellationToken ct) =>
            ToRefund(await SendAsync(HttpMethod.Get, $"refunds/{Safe(refundId)}", null, null, ct));

        public async Task<IReadOnlyList<GatewayRefund>> GetPaymentRefundsAsync(string paymentId, CancellationToken ct)
        {
            var json = await SendAsync(HttpMethod.Get, $"payments/{Safe(paymentId)}/refunds?count=100", null, null, ct);
            return json.GetProperty("items").EnumerateArray().Select(ToRefund).ToList();
        }

        public bool VerifyCheckoutSignature(string orderId, string paymentId, string signature) =>
            Matches($"{orderId}|{paymentId}", signature, _s.KeySecret);

        public bool VerifyWebhookSignature(string rawBody, string signature) =>
            Matches(rawBody, signature, _s.WebhookSecret);

        private static bool Matches(string payload, string signature, string secret)
        {
            if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(secret)) return false;
            var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload));
            var expected = Convert.ToHexString(hash).ToLowerInvariant();
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
        }

        private async Task<JsonElement> SendAsync(HttpMethod method, string url, object? body, string? idempotencyKey, CancellationToken ct)
        {
            using var request = new HttpRequestMessage(method, url);
            if (body != null) request.Content = JsonContent.Create(body);
            if (idempotencyKey != null) request.Headers.Add("X-Refund-Idempotency", idempotencyKey);

            HttpStatusCode status;
            string text;
            try
            {
                using var response = await _http.SendAsync(request, ct);
                status = response.StatusCode;
                text = await response.Content.ReadAsStringAsync(ct);
            }
            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
            {
                _log.LogError(ex, "Razorpay unreachable: {Url}", url);
                throw new GatewayException("Payment gateway is not reachable. Please try again.", false);
            }

            if ((int)status is >= 200 and < 300)
            {
                using var doc = JsonDocument.Parse(text);
                return doc.RootElement.Clone();
            }

            _log.LogWarning("Razorpay {Status} on {Url}: {Body}", (int)status, url, text);
            var definitive = (int)status is >= 400 and < 500 && (int)status is not (408 or 409 or 429);
            throw new GatewayException("Payment gateway rejected or could not process the request.", definitive);
        }

        private static string Safe(string id) => Uri.EscapeDataString(id);

        internal static GatewayPayment ToPayment(JsonElement p) => new(
            p.GetProperty("id").GetString()!, Text(p, "order_id") ?? string.Empty,
            p.GetProperty("amount").GetInt64(), p.GetProperty("currency").GetString()!,
            p.GetProperty("status").GetString()!, Text(p, "method"), p.GetRawText());

        internal static GatewayRefund ToRefund(JsonElement r)
        {
            string? number = null;
            if (r.TryGetProperty("notes", out var notes) && notes.ValueKind == JsonValueKind.Object)
                number = Text(notes, "refund_number");

            return new(r.GetProperty("id").GetString()!, Text(r, "payment_id") ?? string.Empty,
                r.GetProperty("amount").GetInt64(), Text(r, "status") ?? "pending", Text(r, "receipt"), number);
        }

        private static string? Text(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    }
}
