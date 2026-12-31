
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class InventoryUnitRepository : IInventoryUnitRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryUnitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryUnit>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.InventoryUnits
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<InventoryUnit>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryUnits
                .AsNoTracking()
                .Where(x =>
                    x.RoomTypeId == roomTypeId &&
                    x.IsActive)
                .OrderBy(x => x.UnitCode)
                .ToListAsync(cancellationToken);
        }

        public async Task<InventoryUnit?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryUnits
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

        public async Task<bool> UnitCodeExistsAsync(
            long roomTypeId,
            string unitCode,
            long? excludeId,
            CancellationToken cancellationToken)
        {
            return await _context.InventoryUnits
                .AnyAsync(x =>
                    x.RoomTypeId == roomTypeId &&
                    x.UnitCode == unitCode &&
                    (!excludeId.HasValue || x.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task AddAsync(
            InventoryUnit entity,
            CancellationToken cancellationToken)
        {
            await _context.InventoryUnits.AddAsync(
                entity,
                cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
