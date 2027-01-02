using Application.Dtos.Common;
using Application.Dtos.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Finance
{
    public record GatewayPayment(string Id, string OrderId, long Amount, string Currency, string Status, string? Method, string Raw);
    public record GatewayRefund(string Id, string PaymentId, long Amount, string Status, string? Receipt, string? RefundNumber);

    public interface IPaymentGateway
    {
        string Name { get; }
        string PublicKey { get; }
        Task<string> CreateOrderAsync(long paise, string currency, string receipt, CancellationToken ct);
        Task<GatewayPayment> GetPaymentAsync(string paymentId, CancellationToken ct);
        Task<IReadOnlyList<GatewayPayment>> GetOrderPaymentsAsync(string orderId, CancellationToken ct);
        Task<GatewayPayment> CaptureAsync(string paymentId, long paise, string currency, CancellationToken ct);
        Task<GatewayRefund> RefundAsync(string paymentId, long paise, string refundNumber, CancellationToken ct);
        Task<GatewayRefund> GetRefundAsync(string refundId, CancellationToken ct);
        Task<IReadOnlyList<GatewayRefund>> GetPaymentRefundsAsync(string paymentId, CancellationToken ct);
        bool VerifyCheckoutSignature(string orderId, string paymentId, string signature);
        bool VerifyWebhookSignature(string rawBody, string signature);
    }

    // customerId == null  =>  admin scope
    public interface IPaymentService
    {
        Task<InitiatePaymentResponseDto> InitiateAsync(InitiatePaymentDto dto, string customerId, CancellationToken ct);
        Task<PaymentStatusDto> ConfirmAsync(int id, ConfirmPaymentDto dto, string customerId, CancellationToken ct);
        Task<PagedResult<PaymentDto>> ListAsync(PaymentQuery q, string? customerId, CancellationToken ct);
        Task<PaymentDto> GetAsync(int id, string? customerId, CancellationToken ct);
        Task<IReadOnlyList<PaymentDto>> ByBookingAsync(int bookingId, string customerId, CancellationToken ct);
        Task<PaymentStatusDto> ReconcileAsync(int id, bool onlyOpen, CancellationToken ct);
        Task ApplyGatewayPaymentAsync(int id, GatewayPayment payment, CancellationToken ct);
        Task<PagedResult<VendorPaymentDto>> VendorPaymentsAsync(FinanceQuery q, string vendorUserId, CancellationToken ct);
        IReadOnlyList<PaymentMethodDto> Methods();
        Task<BookingPaymentSummaryDto> SummaryAsync(string bookingNumber, string? accessToken, string? userId, CancellationToken ct);
    }

    public interface IRefundService
    {
        Task<PagedResult<RefundDto>> ListAsync(RefundQuery q, string? customerId, CancellationToken ct);
        Task<RefundDto> GetAsync(int id, string? customerId, CancellationToken ct);
        Task<RefundDto> ProcessAsync(int id, string adminId, CancellationToken ct);
        Task<RefundDto> VerifyAsync(int id, CancellationToken ct);
        Task ApplyGatewayRefundAsync(int id, GatewayRefund refund, CancellationToken ct);
        Task CreateForCancellationAsync(int cancellationId, string userId, CancellationToken ct);
    }

    public interface IInvoiceService
    {
        Task<PagedResult<InvoiceDto>> ListAsync(FinanceQuery q, string? customerId, CancellationToken ct);
        Task<InvoiceDto> GetAsync(int id, string? customerId, CancellationToken ct);
        Task<InvoiceDto> GenerateAsync(int bookingId, GenerateInvoiceDto dto, string adminId, CancellationToken ct);
        Task<PdfFileDto> DownloadAsync(int id, string? customerId, CancellationToken ct);
    }

    public interface ILedgerService
    {
        Task<int> VendorIdAsync(string vendorUserId, CancellationToken ct);
        Task<PagedResult<LedgerDto>> ListAsync(LedgerQuery q, int vendorId, CancellationToken ct);
        Task<LedgerDto> GetAsync(int id, int vendorId, CancellationToken ct);
        Task<DashboardDto> DashboardAsync(int vendorId, CancellationToken ct);
        Task<PagedResult<EarningDto>> EarningsAsync(FinanceQuery q, int vendorId, CancellationToken ct);
        Task<LedgerDto> AdjustAsync(LedgerAdjustmentDto dto, string adminId, CancellationToken ct);
        Task<PagedResult<VendorBalanceDto>> SummaryAsync(FinanceQuery q, CancellationToken ct);
    }

    // vendorId == null  =>  admin scope
    public interface ISettlementService
    {
        Task<SettlementDto> GenerateAsync(GenerateSettlementDto dto, string adminId, CancellationToken ct);
        Task<PagedResult<SettlementDto>> ListAsync(SettlementQuery q, int? vendorId, CancellationToken ct);
        Task<SettlementDto> GetAsync(int id, int? vendorId, CancellationToken ct);
        Task<IReadOnlyList<SettlementItemDto>> ItemsAsync(int id, int? vendorId, CancellationToken ct);
        Task<SettlementDto> ApproveAsync(int id, string adminId, CancellationToken ct);
        Task<SettlementDto> MarkPaidAsync(int id, MarkPaidDto dto, string adminId, CancellationToken ct);
        Task<SettlementDto> RejectAsync(int id, RejectSettlementDto dto, string adminId, CancellationToken ct);
    }

    public interface ICommissionService
    {
        Task<PagedResult<CommissionSettingDto>> SettingsAsync(CommissionQuery q, CancellationToken ct);
        Task<CommissionSettingDto> CurrentAsync(int vendorId, CancellationToken ct);
        Task<CommissionSettingDto> UpdateAsync(int vendorId, UpdateCommissionDto dto, string adminId, CancellationToken ct);
        Task<PagedResult<CommissionTransactionDto>> TransactionsAsync(CommissionQuery q, CancellationToken ct);
        Task<CommissionTransactionDto> TransactionAsync(int id, CancellationToken ct);
    }

    public interface IWebhookService
    {
        Task HandleAsync(string gatewayName, string rawBody, string signature, CancellationToken ct);
    }
}
