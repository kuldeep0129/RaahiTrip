using Application.Dtos.Common;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    internal static class FinanceSupport
    {
        public static DateTime IstToday => DateTime.UtcNow.AddHours(5.5).Date;

        public static decimal Money(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
        public static long ToPaise(decimal v) => (long)Math.Round(v * 100, MidpointRounding.AwayFromZero);

        public static string NewNumber(string prefix) =>
            $"{prefix}{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";

        // Transaction already chal rahi ho to usi me shamil ho jata hai
        public static async Task<T> InTransactionAsync<T>(this ApplicationDbContext db, Func<Task<T>> action, CancellationToken ct)
        {
            if (db.Database.CurrentTransaction != null) return await action();

            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var result = await action();
            await tx.CommitAsync(ct);
            return result;
        }

        public static async Task<PagedResult<T>> PageAsync<T>(this IQueryable<T> query, FinanceQuery q, CancellationToken ct)
        {
            var total = await query.LongCountAsync(ct);
            var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync(ct);
            return new PagedResult<T> { Items = items, TotalRecords = total };
        }

        // Webhook aur confirm ek saath capture karein to dusre ko "already captured" milta hai
        public static async Task<GatewayPayment> EnsureCapturedAsync(this IPaymentGateway gateway, GatewayPayment p, CancellationToken ct)
        {
            if (p.Status != "authorized") return p;
            try
            {
                return await gateway.CaptureAsync(p.Id, p.Amount, p.Currency, ct);
            }
            catch (GatewayException ex) when (ex.IsDefinitive)
            {
                var latest = await gateway.GetPaymentAsync(p.Id, ct);
                if (latest.Status == "captured") return latest;
                throw;
            }
        }

        public static bool IsPaid(this PaymentTransactionStatusEnum s) => s is PaymentTransactionStatusEnum.Success
            or PaymentTransactionStatusEnum.PartiallyRefunded or PaymentTransactionStatusEnum.Refunded;
    }
}
