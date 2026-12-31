using Application.Dtos.Common;
using Application.Interface.Repository.Price;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Inventory;
using Domain.Entity.Model.Pricing;
using Domain.Entity.Model.Property;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Price
{
    public class RatePlanRepository : IRatePlanRepository
    {
        private readonly ApplicationDbContext _context;

        public RatePlanRepository(ApplicationDbContext context) => _context = context;

        // NOTE: RoomType me PropertyId field maana gaya hai
        // RoomType IDs return karega
        private IQueryable<long> RoomTypeIds(
            string? ownerId,
            bool publicOnly,
            long? propertyId)
        {
            IQueryable<RoomType> rooms = _context.Set<RoomType>();
            IQueryable<Properties> props = _context.Set<Properties>();

            if (ownerId != null)
                props = props.Where(p => p.userId == ownerId && p.IsActive);

            if (publicOnly)
            {
                rooms = rooms.Where(r => r.IsActive);

                props = props.Where(p =>
                    p.IsActive &&
                    p.ApprovalStatus == PropertyApprovalStatus.Approved.ToString());
            }

            if (propertyId != null)
                props = props.Where(p => p.Id == propertyId.Value);

            return rooms
                .Where(r => props.Any(p => p.Id == r.PropertyId))
                .Select(r => r.Id);
        }

        private IQueryable<RatePlan> Plans(string? ownerId, bool publicOnly, int? propertyId = null)
        {
            IQueryable<RatePlan> query = _context.Set<RatePlan>();

            if (ownerId != null || publicOnly || propertyId != null)
            {
                var roomIds = RoomTypeIds(ownerId, publicOnly, propertyId);
                query = query.Where(x => roomIds.Contains(x.RoomTypeId));
            }
            return publicOnly ? query.Where(x => x.IsActive) : query;
        }

        public Task<RatePlan?> GetPlanAsync(int id, string? ownerId, bool publicOnly, CancellationToken ct) =>
            Plans(ownerId, publicOnly).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<PagedResult<RatePlan>> GetPlansAsync(PaginationRequestDto dto, string? ownerId, bool publicOnly, int? roomTypeId, int? propertyId, string? search, CancellationToken ct)
        {
            var query = Plans(ownerId, publicOnly, propertyId).AsNoTracking();

            if (!publicOnly) query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };
            if (roomTypeId != null) query = query.Where(x => x.RoomTypeId == roomTypeId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.RatePlanName.Contains(term) || x.MealPlan.Contains(term));
            }

            return PageAsync(query.OrderByDescending(x => x.Id), dto, ct);
        }

        public Task<bool> RoomTypeAllowedAsync(long roomTypeId, string? ownerId, CancellationToken ct)
        {
            var query = _context.Set<RoomType>().Where(r => r.Id == roomTypeId && r.IsActive);
            if (ownerId != null)
            {
                var roomIds = RoomTypeIds(ownerId, false, null);
                query = query.Where(r => roomIds.Contains(r.Id));
            }
            return query.AnyAsync(ct);
        }

        public Task<bool> PolicyActiveAsync(int id, CancellationToken ct) =>
            _context.Set<CancellationPolicy>().AnyAsync(x => x.Id == id && x.IsActive, ct);

        public Task<bool> PlanNameExistsAsync(long roomTypeId, string name, int excludeId, CancellationToken ct) =>
            _context.Set<RatePlan>().AnyAsync(x => x.RoomTypeId == roomTypeId && x.RatePlanName == name && x.Id != excludeId, ct);

        // soft deleted rows bhi aati hain, taaki duplicate date na bane
        public Task<List<RatePlanDailyPrice>> GetPricesAsync(int ratePlanId, DateTime from, DateTime to, CancellationToken ct) =>
            _context.Set<RatePlanDailyPrice>()
                .Where(x => x.RatePlanId == ratePlanId && x.PriceDate >= from && x.PriceDate <= to)
                .OrderBy(x => x.PriceDate).ToListAsync(ct);

        public Task<RatePlanDailyPrice?> GetPriceAsync(int id, string? ownerId, CancellationToken ct)
        {
            var planIds = Plans(ownerId, false).Select(p => p.Id);
            return _context.Set<RatePlanDailyPrice>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && planIds.Contains(x.RatePlanId), ct);
        }

        public Task<PagedResult<RatePlanDailyPrice>> GetPriceListAsync(PaginationRequestDto dto, int? ratePlanId, DateTime? from, DateTime? to, string? ownerId, bool openOnly, CancellationToken ct)
        {
            var query = _context.Set<RatePlanDailyPrice>().AsNoTracking().Where(x => x.IsActive);

            if (ownerId != null)
            {
                var planIds = Plans(ownerId, false).Select(p => p.Id);
                query = query.Where(x => planIds.Contains(x.RatePlanId));
            }
            if (ratePlanId != null) query = query.Where(x => x.RatePlanId == ratePlanId);
            if (from != null) query = query.Where(x => x.PriceDate >= from);
            if (to != null) query = query.Where(x => x.PriceDate <= to);
            if (openOnly) query = query.Where(x => !x.IsClosed);

            return PageAsync(query.OrderBy(x => x.PriceDate).ThenBy(x => x.RatePlanId), dto, ct);
        }

        public async Task AddAsync<T>(T entity, CancellationToken ct) where T : class =>
            await _context.Set<T>().AddAsync(entity, ct);

        public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

        private static async Task<PagedResult<T>> PageAsync<T>(IQueryable<T> query, PaginationRequestDto dto, CancellationToken ct)
        {
            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.Skip(skip).Take(dto.PageSize).ToListAsync(ct);
            return new PagedResult<T> { Items = items, TotalRecords = total };
        }
    }
}
