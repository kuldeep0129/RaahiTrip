
using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IInventoryUnitRepository
    {
        Task<List<InventoryUnit>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryUnit>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<InventoryUnit?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<bool> UnitCodeExistsAsync(
            long roomTypeId,
            string unitCode,
            long? excludeId,
            CancellationToken cancellationToken);

        Task AddAsync(
            InventoryUnit entity,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
