
using Application.Dtos.Common;
using Application.Interface.Repository.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Events
{
    public class EventDateRuleRepository : IEventDateRuleRepository
    {
        private readonly ApplicationDbContext _context;

        public EventDateRuleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task CreateAsync(
            EventDateRule entity,
            CancellationToken ct = default)
        {
            await _context.EventDateRules.AddAsync(entity, ct);
        }

        // GET BY ID
        public async Task<EventDateRule?> GetByIdAsync(
            long id,
            CancellationToken ct = default)
        {
            return await _context.EventDateRules
                .Include(x => x.Event)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        // GET LIST
        public async Task<PagedResult<EventDateRule>> GetListAsync(
            PaginationRequestDto dto,
            long? eventId,
            string? ruleType,
            CancellationToken ct = default)
        {
            IQueryable<EventDateRule> query =
                _context.EventDateRules
                    .AsNoTracking()
                    .Include(x => x.Event);

            if (eventId.HasValue)
            {
                query = query.Where(x => x.EventId == eventId.Value);
            }

            if (!string.IsNullOrWhiteSpace(ruleType))
            {
                query = query.Where(x => x.RuleType == ruleType);
            }

            var totalRecords = await query.LongCountAsync(ct);

            var skip = (int)Math.Min(
                ((long)dto.Page - 1) * dto.PageSize,
                int.MaxValue);

            var items = await query
                .OrderBy(x => x.Priority)
                .ThenByDescending(x => x.Id)
                .Skip(skip)
                .Take(dto.PageSize)
                .ToListAsync(ct);

            return new PagedResult<EventDateRule>
            {
                Items = items,
                TotalRecords = totalRecords
            };
        }

        // CHECK EVENT EXISTS
        public async Task<bool> EventExistsAsync(
            long eventId,
            CancellationToken ct = default)
        {
            return await _context.Events
                .AnyAsync(x => x.Id == eventId, ct);
        }
    }
}
