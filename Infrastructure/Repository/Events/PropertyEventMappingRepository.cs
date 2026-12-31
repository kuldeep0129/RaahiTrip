using Application.Dtos.Common;
using Application.Interface.Repository.Events;
using Domain.Common.ConstrantEnums;
using Domain.Entity.Model.Master.Events;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Events
{
    public class PropertyEventMappingRepository
        : IPropertyEventMappingRepository
    {
        private readonly ApplicationDbContext _context;

        public PropertyEventMappingRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task CreateAsync(
            PropertyEventMapping entity,
            CancellationToken ct = default)
        {
            await _context.PropertyEventMappings.AddAsync(entity, ct);
        }

        // GET BY ID
        public Task<PropertyEventMapping?> GetByIdAsync(
            long id,
            CancellationToken ct = default)
        {
            return _context.PropertyEventMappings
                .Include(x => x.EventZone)
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        // GET LIST WITH FILTER AND PAGINATION
        public async Task<PagedResult<PropertyEventMapping>> GetListAsync(
            PaginationRequestDto dto,
            long? propertyId,
            long? eventZoneId,
            string? approvalStatus,
            CancellationToken ct = default)
        {
            IQueryable<PropertyEventMapping> query =
                _context.PropertyEventMappings
                    .AsNoTracking()
                    .Include(x => x.EventZone);

            if (propertyId.HasValue)
            {
                query = query.Where(
                    x => x.PropertyId == propertyId.Value);
            }

            if (eventZoneId.HasValue)
            {
                query = query.Where(
                    x => x.EventZoneId == eventZoneId.Value);
            }

            if (!string.IsNullOrWhiteSpace(approvalStatus))
            {
                query = query.Where(
                    x => x.EventApprovalStatus == approvalStatus);
            }

            query = dto.Type switch
            {
                EntityStatusType.InActive => query.Where(
                    x => x.EventApprovalStatus == "Rejected"),

                EntityStatusType.All => query,

                _ => query.Where(
                    x => x.EventApprovalStatus == "Approved" ||
                         x.EventApprovalStatus == "Pending")
            };

            var total = await query.LongCountAsync(ct);

            var skip = (int)Math.Min(
                ((long)dto.Page - 1) * dto.PageSize,
                int.MaxValue);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip(skip)
                .Take(dto.PageSize)
                .ToListAsync(ct);

            return new PagedResult<PropertyEventMapping>
            {
                Items = items,
                TotalRecords = total
            };
        }

        // CHECK DUPLICATE MAPPING
        public Task<bool> IsMappingExistsAsync(
            long propertyId,
            long eventZoneId,
            long? excludeId = null,
            CancellationToken ct = default)
        {
            return _context.PropertyEventMappings.AnyAsync(
                x => x.PropertyId == propertyId &&
                     x.EventZoneId == eventZoneId &&
                     (excludeId == null || x.Id != excludeId),
                ct);
        }

        // CHECK EVENT ZONE
        public Task<bool> EventZoneExistsAsync(
            long eventZoneId,
            CancellationToken ct = default)
        {
            return _context.EventZones.AnyAsync(
                x => x.Id == eventZoneId && x.IsActive,
                ct);
        }
    }
}