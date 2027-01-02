using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Interface.Services.Finance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebApi.Controlleres.Finance
{
    [Route("api/finance")]
    [AllowAnonymous]
    public class PublicFinanceController : FinanceControllerBase
    {
        private readonly IPaymentService _payments;
        private readonly IWebhookService _webhooks;

        public PublicFinanceController(IPaymentService payments, IWebhookService webhooks)
        {
            _payments = payments;
            _webhooks = webhooks;
        }

        [HttpGet("payment-methods")]
        public IActionResult Methods() => Data(_payments.Methods());

        [HttpPost("webhooks/{gatewayName}")]
        [HttpPost("refund-webhooks/{gatewayName}")]
        [RequestSizeLimit(256 * 1024)]
        public async Task<IActionResult> Webhook(string gatewayName, CancellationToken ct)
        {
            // Signature raw body par banta hai, isliye model binding nahi
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            var body = await reader.ReadToEndAsync(ct);
            await _webhooks.HandleAsync(gatewayName, body, Request.Headers["X-Razorpay-Signature"].ToString(), ct);
            return Ok();
        }

        [HttpGet("booking-payment-summary/{bookingNumber}")]
        [EnableRateLimiting("auth-sensitive")]
        public async Task<IActionResult> Summary(string bookingNumber,
            [FromHeader(Name = "X-Access-Token")] string? accessToken, CancellationToken ct)
        {
            // Login hua owner ya initiate se mila access token
            var userId = User.FindFirst("sub")?.Value;
            return Data(await _payments.SummaryAsync(bookingNumber, accessToken, userId, ct));
        }
    }
}
