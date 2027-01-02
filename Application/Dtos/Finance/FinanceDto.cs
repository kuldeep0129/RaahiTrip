using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Finance
{
    public class FinanceQuery
    {
        [Range(1, 1_000_000)] public int Page { get; set; } = 1;
        [Range(1, 100)] public int PageSize { get; set; } = 10;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        [MaxLength(50)] public string? Search { get; set; }
    }
    public class PaymentQuery : FinanceQuery
    {
        public PaymentTransactionStatusEnum? Status { get; set; }
        public PaymentMethodEnum? Method { get; set; }
        public int? BookingId { get; set; }
    }
    public class RefundQuery : FinanceQuery { public RefundStatusEnum? Status { get; set; } }
    public class LedgerQuery : FinanceQuery
    {
        public VendorLedgerEntryTypeEnum? EntryType { get; set; }
        public int? BookingId { get; set; }
    }
    public class SettlementQuery : FinanceQuery
    {
        public SettlementStatusEnum? Status { get; set; }
        public int? VendorId { get; set; }
    }
    public class CommissionQuery : FinanceQuery
    {
        public CommissionTypeEnum? CommissionType { get; set; }
        public string? VendorUserId { get; set; }
    }

    // ---------- Requests ----------
    public class InitiatePaymentDto
    {
        [Range(1, int.MaxValue)] public int BookingId { get; set; }
        [Required, EnumDataType(typeof(PaymentMethodEnum))] public PaymentMethodEnum? PaymentMethod { get; set; }
        // Amount client se kabhi nahi lete
    }
    public class ConfirmPaymentDto
    {
        [Required] public string RazorpayOrderId { get; set; } = string.Empty;
        [Required] public string RazorpayPaymentId { get; set; } = string.Empty;
        [Required] public string RazorpaySignature { get; set; } = string.Empty;
    }
    public class GenerateInvoiceDto
    {
        [RegularExpression(@"^\d{2}[A-Z]{5}\d{4}[A-Z][A-Z\d]Z[A-Z\d]$", ErrorMessage = "Invalid GSTIN.")]
        public string? CustomerGstin { get; set; }
    }
    public class LedgerAdjustmentDto
    {
        [Range(1, int.MaxValue)] public int VendorId { get; set; }
        [Required, EnumDataType(typeof(VendorLedgerEntryTypeEnum))] public VendorLedgerEntryTypeEnum? EntryType { get; set; }
        [Range(0.01, 10_000_000)] public decimal Amount { get; set; }
        [Required, MaxLength(50)] public string ApprovalReference { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string Description { get; set; } = string.Empty;
    }
    public class GenerateSettlementDto
    {
        [Range(1, int.MaxValue)] public int VendorId { get; set; }
        [Required] public DateTime? PeriodStart { get; set; }
        [Required] public DateTime? PeriodEnd { get; set; }
    }
    public class MarkPaidDto { [Required, MaxLength(100)] public string PayoutReference { get; set; } = string.Empty; }
    public class RejectSettlementDto { [Required, MaxLength(500)] public string Remarks { get; set; } = string.Empty; }
    public class UpdateCommissionDto
    {
        [Required, EnumDataType(typeof(CommissionTypeEnum))] public CommissionTypeEnum? CommissionType { get; set; }
        [Range(0.01, 1_000_000)] public decimal CommissionValue { get; set; }
        public DateTime? EffectiveFrom { get; set; }   // null = aaj se
    }

    // ---------- Responses ----------
    public record InitiatePaymentResponseDto(int PaymentId, string TransactionNumber, string KeyId,
        string GatewayOrderId, long AmountInPaise, string CurrencyCode, string BookingNumber, string SummaryAccessToken);

    public record PaymentDto(int Id, int BookingId, string BookingNumber, string TransactionNumber, string GatewayName,
        string GatewayOrderId, string? GatewayPaymentId, PaymentMethodEnum PaymentMethod, decimal Amount,
        string CurrencyCode, PaymentTransactionStatusEnum Status, DateTime CreatedAt, DateTime? PaidAt);

    public record PaymentStatusDto(int PaymentId, PaymentTransactionStatusEnum Status, DateTime? PaidAt);

    public record RefundDto(int Id, string RefundNumber, int PaymentId, int BookingId, string BookingNumber,
        int? BookingCancellationId, decimal Amount, RefundStatusEnum Status, string? GatewayRefundId,
        DateTime CreatedAt, DateTime? RefundedAt);

    public record InvoiceDto(int Id, string InvoiceNumber, DateTime InvoiceDate, int BookingId, string BookingNumber,
        string? CustomerGstin, decimal TaxableAmount, decimal Cgst, decimal Sgst, decimal Igst, decimal TotalAmount);

    public record PdfFileDto(byte[] Content, string FileName);

    public record LedgerDto(int Id, int VendorId, int? BookingId, int? SettlementId, VendorLedgerEntryTypeEnum EntryType,
        decimal Debit, decimal Credit, string ReferenceNumber, string? Description, DateTime EntryDate);

    public record VendorBalanceDto(int VendorId, string? VendorName, decimal TotalCredit, decimal TotalDebit, decimal Balance);

    public record DashboardDto(decimal TotalEarnings, decimal TotalCommission, decimal CommissionTax,
        decimal Adjustments, decimal TotalPaidOut, decimal Payable, decimal InSettlement);

    public record EarningDto(int BookingId, string BookingNumber, DateTime CheckOutDate, decimal Gross,
        decimal Commission, decimal CommissionTax, decimal Refund, decimal Net);

    public record VendorPaymentDto(int BookingId, string BookingNumber, decimal VendorBookingAmount,
        PaymentTransactionStatusEnum PaymentStatus, DateTime? PaidAt);

    public record SettlementDto(int Id, string SettlementNumber, int VendorId, DateTime PeriodStart, DateTime PeriodEnd,
        decimal GrossAmount, decimal CommissionAmount, decimal TaxAmount, decimal RefundAdjustment,
        decimal OtherAdjustment, decimal NetPayable, SettlementStatusEnum Status, DateTime? PaidAt,
        string? PayoutReference, string? Remarks);

    public record SettlementItemDto(int Id, int BookingId, string BookingNumber, decimal GrossAmount,
        decimal CommissionAmount, decimal NetAmount);

    public record CommissionSettingDto(int Id, int VendorId, string? VendorName, CommissionTypeEnum? CommissionType,
        decimal? CommissionValue, DateTime? EffectiveFrom, DateTime? EffectiveTo, bool IsActive);

    public record CommissionTransactionDto(int Id, string VendorUserId, int BookingId, string BookingNumber,
        CommissionTypeEnum CommissionType, decimal Rate, decimal CommissionAmount, decimal TaxAmount, DateTime CreatedAt);

    public record PaymentMethodDto(PaymentMethodEnum Method, string Name);

    public record BookingPaymentSummaryDto(string BookingNumber, string BookingStatus, string CurrencyCode,
        decimal GrandTotal, decimal PaidAmount, decimal BalanceDue, PaymentTransactionStatusEnum? LastPaymentStatus);
}
