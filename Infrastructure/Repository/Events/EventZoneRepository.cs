using Application.Dtos.Common;
using Application.Interface.Repository.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Events
{
    public class EventZoneRepository : IEventZoneRepository
    {
        private readonly ApplicationDbContext _context;

        public EventZoneRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(
            EventZone entity,
            CancellationToken ct = default)
        {
            await _context.EventZones.AddAsync(entity, ct);
        }

        public Task<EventZone?> GetByIdAsync(
            long id,
            CancellationToken ct = default)
        {
            return _context.EventZones
                .Include(x => x.Event)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<PagedResult<EventZone>> GetListAsync(
            PaginationRequestDto dto,
            long? eventId,
            string? search,
            CancellationToken ct = default)
        {
            IQueryable<EventZone> query = _context.EventZones
                .AsNoTracking()
                .Include(x => x.Event);

            if (eventId.HasValue)
            {
                query = query.Where(x => x.EventId == eventId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();

                query = query.Where(x =>
                    x.ZoneName.Contains(text) ||
                    x.ZoneCode.Contains(text));
            }

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(x => !x.IsActive),
                EntityStatusType.All => query,
                _ => query.Where(x => x.IsActive)
            };

            var total = await query.LongCountAsync(ct);

            var skip = (int)Math.Min(
                ((long)dto.Page - 1) * dto.PageSize,
                int.MaxValue);

            var items = await query
                .OrderBy(x => x.ZoneName)
                .ThenBy(x => x.Id)
                .Skip(skip)
                .Take(dto.PageSize)
                .ToListAsync(ct);

            return new PagedResult<EventZone>
            {
                Items = items,
                TotalRecords = total
            };
        }

        public Task<bool> IsZoneCodeExistsAsync(
            long eventId,
            string zoneCode,
            long? excludeId = null,
            CancellationToken ct = default)
        {
            return _context.EventZones.AnyAsync(
                x => x.EventId == eventId &&
                     x.ZoneCode == zoneCode &&
                     (excludeId == null || x.Id != excludeId),
                ct);
        }

        public Task<bool> EventExistsAsync(
            long eventId,
            CancellationToken ct = default)
        {
            return _context.Events.AnyAsync(
                x => x.Id == eventId && x.IsActive,
                ct);
        }
    }
}