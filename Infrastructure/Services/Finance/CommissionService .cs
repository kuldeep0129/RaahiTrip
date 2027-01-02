using Application.Common.Exceptions;
using Application.Dtos.Common;
using Application.Dtos.Finance;
using Application.Interface.Services.Finance;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Finance;
using Domain.Entity.Model.Vendor;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Finance
{
    public sealed class CommissionService : ICommissionService
    {
        private readonly ApplicationDbContext _db;
        public CommissionService(ApplicationDbContext db) => _db = db;

        private static CommissionSettingDto ToDto(VendorCommissionSettings c, Vendors v) => new(c.Id,v.Id,v.VendorName,c.CommissionType.ToCommissionType(),c.CommissionValue,c.EffectiveFrom,c.EffectiveTo,c.IsActive);
        public async Task<PagedResult<CommissionSettingDto>> SettingsAsync(CommissionQuery q, CancellationToken ct)
        {
            var query = from c in _db.VendorCommissionSettings.AsNoTracking()
                        join v in _db.Vendors.AsNoTracking() on c.UserId equals v.userId
                        where c.CommissionType != null
                        select new { c, v };

            if (q.VendorUserId != null) query = query.Where(x => x.c.UserId == q.VendorUserId);
            if (q.CommissionType != null)
            {
                var names = q.CommissionType == CommissionTypeEnum.Fixed ? new[] { "Fixed", "Flat" } : new[] { "Percentage" };
                query = query.Where(x => names.Contains(x.c.CommissionType));
            }
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(x => x.v.VendorName!.Contains(q.Search));

            var total = await query.LongCountAsync(ct);
            var rows = await query.OrderByDescending(x => x.c.Id)
                .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync(ct);

            return new PagedResult<CommissionSettingDto> { TotalRecords = total, Items = rows.Select(x => ToDto(x.c, x.v)).ToList() };
        }

        private async Task<Vendors> VendorAsync(int vendorId, CancellationToken ct) =>
            await _db.Vendors.FirstOrDefaultAsync(v => v.Id == vendorId, ct)
            ?? throw new NotFoundException("Vendor not found.");

        public async Task<CommissionSettingDto> CurrentAsync(int vendorId, CancellationToken ct)
        {
            var vendor = await VendorAsync(vendorId, ct);
            var today = FinanceSupport.IstToday;
            var current = await _db.VendorCommissionSettings.AsNoTracking()
                .Where(c => c.UserId == vendor.userId && c.IsActive && c.CommissionType != null
                            && c.EffectiveFrom <= today && (c.EffectiveTo == null || c.EffectiveTo >= today))
                .OrderByDescending(c => c.EffectiveFrom).FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("No active commission setting. Default commission applies.");

            return ToDto(current, vendor);
        }

        public Task<CommissionSettingDto> UpdateAsync(int vendorId, UpdateCommissionDto dto, string adminId, CancellationToken ct) =>
            _db.InTransactionAsync(async () =>
            {
                var type = dto.CommissionType!.Value;
                var today = FinanceSupport.IstToday;
                var from = dto.EffectiveFrom?.Date ?? today;
                if (from < today) throw new AppException("EffectiveFrom cannot be in the past.");
                if (type == CommissionTypeEnum.Percentage && dto.CommissionValue > 100)
                    throw new AppException("Percentage cannot exceed 100.");

                var vendor = await VendorAsync(vendorId, ct);
                var userId = vendor.userId ?? throw new ConflictException("Vendor has no user account.");

                var open = await _db.VendorCommissionSettings
                    .Where(c => c.UserId == userId && c.IsActive && c.CommissionType != null
                                && (c.EffectiveTo == null || c.EffectiveTo >= from))
                    .ToListAsync(ct);

                foreach (var old in open)
                {
                    if (old.EffectiveFrom >= from) old.IsActive = false;
                    else old.EffectiveTo = from.AddDays(-1);
                    old.UpdateBy = adminId;
                }

                var setting = new VendorCommissionSettings
                {
                    UserId = userId,
                    // Existing profile module ke saath compatible
                    CommissionType = type == CommissionTypeEnum.Fixed ? "Flat" : "Percentage",
                    CommissionValue = dto.CommissionValue,
                    EffectiveFrom = from,
                    CreateBy = adminId
                };
                _db.VendorCommissionSettings.Add(setting);
                await _db.SaveChangesAsync(ct);
                return ToDto(setting, vendor);
            }, ct);

        private static IQueryable<CommissionTransactionDto> Project(IQueryable<CommissionTransactions> query) =>
            query.Select(c => new CommissionTransactionDto(c.Id, c.VendorId, c.BookingId, c.Booking!.BookingNumber,
                c.CommissionType.ToEnum<CommissionTypeEnum>(), c.CommissionRate, c.CommissionAmount, c.TaxAmount, c.CreateAt));

        public Task<PagedResult<CommissionTransactionDto>> TransactionsAsync(CommissionQuery q, CancellationToken ct)
        {
            var query = _db.CommissionTransactions.AsNoTracking();
            if (q.VendorUserId != null) query = query.Where(c => c.VendorId == q.VendorUserId);
            if (q.CommissionType != null) query = query.Where(c => c.CommissionType == q.CommissionType.ToString());
            if (q.FromDate != null) query = query.Where(c => c.CreateAt >= q.FromDate.Value.Date);
            if (q.ToDate != null) query = query.Where(c => c.CreateAt < q.ToDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(c => c.Booking!.BookingNumber.Contains(q.Search));

            return Project(query.OrderByDescending(c => c.Id)).PageAsync(q, ct);
        }

        public async Task<CommissionTransactionDto> TransactionAsync(int id, CancellationToken ct) =>
            await Project(_db.CommissionTransactions.AsNoTracking().Where(c => c.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Commission transaction not found.");
    }
}
