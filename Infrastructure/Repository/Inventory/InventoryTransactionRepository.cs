
using Application.Interface.Repository.Inventory;
using Domain.Entity.Model.Inventory;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Inventory;

public class InventoryTransactionRepository
    : IInventoryTransactionRepository
{
    private readonly ApplicationDbContext _context;

    public InventoryTransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryTransaction>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<InventoryTransaction>> GetByRoomTypeIdAsync(
        long roomTypeId,
        CancellationToken cancellationToken)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .Where(x => x.RoomTypeId == roomTypeId)
            .OrderByDescending(x => x.TransactionDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<InventoryTransaction?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.InventoryTransactions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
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

    public async Task AddAsync(
        InventoryTransaction entity,
        CancellationToken cancellationToken)
    {
        await _context.InventoryTransactions.AddAsync(
            entity,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
