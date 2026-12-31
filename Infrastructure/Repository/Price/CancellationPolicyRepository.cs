// Path: Infrastructure/Repository/Pricing/CancellationPolicyRepository.cs
using Application.Dtos.Common;
using Application.Interface.Repository.Price;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Model.Pricing;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Pricing
{
    public class CancellationPolicyRepository : ICancellationPolicyRepository
    {
        private readonly ApplicationDbContext _context;

        public CancellationPolicyRepository(ApplicationDbContext context) => _context = context;

        public Task<CancellationPolicy?> GetByIdAsync(int id, CancellationToken ct = default) =>
            _context.Set<CancellationPolicy>().Include(x => x.Rules).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
            _context.Set<CancellationPolicy>().AnyAsync(x => x.PolicyName == name && x.Id != excludeId, ct);

        public async Task<PagedResult<CancellationPolicy>> GetListAsync(PaginationRequestDto dto, string? search, bool activeOnly, CancellationToken ct = default)
        {
            IQueryable<CancellationPolicy> query = _context.Set<CancellationPolicy>().AsNoTracking()
                .Include(x => x.Rules.Where(r => r.IsActive));

            if (activeOnly) query = query.Where(x => x.IsActive);
            else query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.PolicyName.Contains(term) || x.PolicyType.Contains(term));
            }

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);
            var items = await query.OrderByDescending(x => x.Id)
                .Skip(skip).Take(dto.PageSize).ToListAsync(ct);

            return new PagedResult<CancellationPolicy> { Items = items, TotalRecords = total };
        }

        public Task<int?> GetPolicyIdByBookingAsync(int bookingId, string customerId, CancellationToken ct = default)
        {
            // TODO: Booking entity ke hisaab se ye query lagayein (abhi hamesha "not found" aayega)
            // return _context.Set<Booking>()
            //     .Where(b => b.Id == bookingId && b.CustomerId == customerId)   // sirf apni booking
            //     .Select(b => (int?)b.CancellationPolicyId)
            //     .FirstOrDefaultAsync(ct);
            return Task.FromResult<int?>(null);
        }

        public async Task CreateAsync(CancellationPolicy policy, CancellationToken ct = default) =>
            await _context.Set<CancellationPolicy>().AddAsync(policy, ct);

        public Task<CancellationPolicyRule?> GetRuleByIdAsync(int id, CancellationToken ct = default) =>
            _context.Set<CancellationPolicyRule>().Include(x => x.CancellationPolicy)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task CreateRuleAsync(CancellationPolicyRule rule, CancellationToken ct = default) =>
            await _context.Set<CancellationPolicyRule>().AddAsync(rule, ct);

        public Task SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
    }
}
