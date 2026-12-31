using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory
{
    public class InventoryBlockRepository : IInventoryBlockRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryBlockRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryBlock>> GetAllAsync()
        {
            return await _context.InventoryBlocks
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<InventoryBlock>> GetByRoomTypeIdAsync(
            long roomTypeId)
        {
            return await _context.InventoryBlocks
                .AsNoTracking()
                .Where(x => x.RoomTypeId == roomTypeId && x.IsActive)
                .OrderBy(x => x.StartDate)
                .ToListAsync();
        }

        public async Task<InventoryBlock?> GetByIdAsync(long id)
        {
            return await _context.InventoryBlocks
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> RoomTypeExistsAsync(long roomTypeId)
        {
            return await _context.RoomTypes
                .AnyAsync(x => x.Id == roomTypeId && x.IsActive);
        }

        public async Task<bool> InventoryUnitExistsAsync(
            long inventoryUnitId,
            long roomTypeId)
        {
            return await _context.InventoryUnits
                .AnyAsync(x =>
                    x.Id == inventoryUnitId &&
                    x.RoomTypeId == roomTypeId &&
                    x.IsActive);
        }

        public async Task AddAsync(InventoryBlock entity)
        {
            await _context.InventoryBlocks.AddAsync(entity);
        }

        public void Update(InventoryBlock entity)
        {
            _context.InventoryBlocks.Update(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}