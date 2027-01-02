using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{

    public static class FinanceEnumConverter
    {
        // STRING -> ENUM
        public static TEnum ToEnum<TEnum>(this string? value)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(
                    $"{typeof(TEnum).Name} value cannot be null or empty.");

            if (Enum.TryParse<TEnum>(value.Trim(), true, out var result)
                && Enum.IsDefined(typeof(TEnum), result))
            {
                return result;
            }

            throw new InvalidOperationException(
                $"Invalid {typeof(TEnum).Name} value: '{value}'.");
        }

        // NULLABLE STRING -> NULLABLE ENUM
        public static TEnum? ToNullableEnum<TEnum>(this string? value)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.ToEnum<TEnum>();
        }

        // ENUM -> STRING (Database)
        public static string ToDbString<TEnum>(this TEnum value)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(typeof(TEnum), value))
                throw new ArgumentOutOfRangeException(nameof(value));

            return value.ToString();
        }

        // STRING -> ENUM VALIDATION
        public static bool IsValidEnum<TEnum>(this string? value)
            where TEnum : struct, Enum
        {
            return !string.IsNullOrWhiteSpace(value)
                && Enum.TryParse<TEnum>(value.Trim(), true, out var result)
                && Enum.IsDefined(typeof(TEnum), result);
        }

        // Payment status
        public static bool IsPaid(this string? value)
        {
            if (!value.IsValidEnum<PaymentTransactionStatusEnum>())
                return false;

            var status = value.ToEnum<PaymentTransactionStatusEnum>();

            return status is
                PaymentTransactionStatusEnum.Success
                or PaymentTransactionStatusEnum.PartiallyRefunded
                or PaymentTransactionStatusEnum.Refunded;
        }

        // Payment status helper
        public static bool IsPaymentSuccessful(this string? value)
        {
            return value.ToNullableEnum<PaymentTransactionStatusEnum>()
                == PaymentTransactionStatusEnum.Success;
        }

        // Settlement status helper
        public static bool IsSettlementPaid(this string? value)
        {
            return value.ToNullableEnum<SettlementStatusEnum>()
                == SettlementStatusEnum.Paid;
        }

        // Refund status helper
        public static bool IsRefundSuccessful(this string? value)
        {
            return value.ToNullableEnum<RefundStatusEnum>()
                == RefundStatusEnum.Success;
        }

        // Commission compatibility: old Profile module uses Flat
        public static CommissionTypeEnum? ToCommissionType(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim().ToLowerInvariant() switch
            {
                "percentage" => CommissionTypeEnum.Percentage,
                "fixed" => CommissionTypeEnum.Fixed,
                "flat" => CommissionTypeEnum.Fixed,
                _ => null
            };
        }
    }
}
