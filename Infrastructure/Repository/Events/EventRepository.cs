using Application.Dtos.Common;
using Application.Interface.Repository.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Events
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context;

        public EventRepository(ApplicationDbContext context) => _context = context;

        public async Task CreateAsync(Event entity, CancellationToken ct = default) =>
            await _context.Events.AddAsync(entity, ct);

        public Task<Event?> GetByIdAsync(long id, CancellationToken ct = default) =>
            _context.Events.Include(x => x.Destination)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<PagedResult<Event>> GetListAsync(PaginationRequestDto dto, int? destinationId, string? search, CancellationToken ct = default)
        {
            IQueryable<Event> query = _context.Events.AsNoTracking()
                .Include(x => x.Destination);

            if (destinationId.HasValue)
                query = query.Where(x => x.DestinationId == destinationId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(x => x.EventName.Contains(text) || x.EventCode.Contains(text));
            }

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);
            var skip = (int)Math.Min(((long)dto.Page - 1) * dto.PageSize, int.MaxValue);

            var items = await query
                .OrderByDescending(x => x.StartDate).ThenBy(x => x.Id)
                .Skip(skip).Take(dto.PageSize)
                .ToListAsync(ct);

            return new PagedResult<Event> { Items = items, TotalRecords = total };
        }

        public Task<bool> IsEventCodeExistsAsync(string eventCode, long? excludeId = null, CancellationToken ct = default) =>
            _context.Events.AnyAsync(x => x.EventCode == eventCode && (excludeId == null || x.Id != excludeId), ct);

        public Task<bool> DestinationExistsAsync(int destinationId, CancellationToken ct = default) =>
            _context.Destinations.AnyAsync(x => x.Id == destinationId && x.IsActive, ct);
    }
}