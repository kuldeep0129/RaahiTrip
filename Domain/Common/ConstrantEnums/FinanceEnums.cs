using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common.ConstrantEnums
{
    public enum PaymentMethodEnum
    {
        UPI = 1,
        Card = 2,
        NetBanking = 3,
        Wallet = 4,
        Cash = 5,
        BankTransfer = 6
    }

    public enum PaymentTransactionStatusEnum
    {
        Initiated = 1,
        Pending = 2,
        Authorized = 3,
        Success = 4,
        Failed = 5,
        Cancelled = 6,
        Expired = 7,
        PartiallyRefunded = 8,
        Refunded = 9
    }

    public enum RefundStatusEnum
    {
        Pending = 1,
        Processing = 2,
        Success = 3,
        Failed = 4,
        Rejected = 5,
        Cancelled = 6
    }

    public enum VendorLedgerEntryTypeEnum
    {
        BookingCredit = 1,
        CommissionDebit = 2,
        CommissionTaxDebit = 3,
        RefundDebit = 4,
        SettlementDebit = 5,
        AdjustmentCredit = 6,
        AdjustmentDebit = 7,
        CommissionTaxReversalCredit = 8,
        CommissionReversalCredit = 9
    }

    public enum SettlementStatusEnum
    {
        Draft = 1,
        PendingApproval = 2,
        Approved = 3,
        Processing = 4,
        Paid = 5,
        Failed = 6,
        Rejected = 7,
        Cancelled = 8
    }

    public enum CommissionTypeEnum
    {
        Percentage = 1,
        Fixed = 2
    }
}
