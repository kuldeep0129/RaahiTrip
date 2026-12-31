
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class InventoryDailyRepository : IInventoryDailyRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryDailyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryDaily>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.InventoryDailies
                .AsNoTracking()
                .OrderBy(x => x.InventoryDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<InventoryDaily>> GetByRoomTypeIdAsync(
            long roomTypeId,
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryDailies
                .AsNoTracking()
                .Where(x =>
                    x.RoomTypeId == roomTypeId &&
                    x.InventoryDate >= fromDate.Date &&
                    x.InventoryDate <= toDate.Date)
                .OrderBy(x => x.InventoryDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<InventoryDaily?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryDailies
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.RoomTypes
                .AnyAsync(
                    x => x.Id == roomTypeId && x.IsActive,
                    cancellationToken);
        }

        public async Task<bool> InventoryDateExistsAsync(
            long roomTypeId,
            DateTime inventoryDate,
            long? excludeId,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryDailies
                .AnyAsync(x =>
                    x.RoomTypeId == roomTypeId &&
                    x.InventoryDate == inventoryDate.Date &&
                    (!excludeId.HasValue || x.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task AddAsync(
            InventoryDaily entity,
            CancellationToken cancellationToken)
        {
            await _context.InventoryDailies.AddAsync(
                entity,
                cancellationToken);
        }

        public void SetOriginalVersion(
            InventoryDaily entity,
            byte[] version)
        {
            _context.Entry(entity)
                .Property(x => x.Version)
                .OriginalValue = version;
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
