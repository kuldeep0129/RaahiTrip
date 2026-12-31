
using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory;

public interface IInventoryTransactionRepository
{
    Task<List<InventoryTransaction>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<List<InventoryTransaction>> GetByRoomTypeIdAsync(
        long roomTypeId,
        CancellationToken cancellationToken);

    Task<InventoryTransaction?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken);

    Task<bool> RoomTypeExistsAsync(
        long roomTypeId,
        CancellationToken cancellationToken);

    Task AddAsync(
        InventoryTransaction entity,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}
