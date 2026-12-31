
using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IInventoryDailyRepository
    {
        Task<List<InventoryDaily>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryDaily>> GetByRoomTypeIdAsync(
            long roomTypeId,
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken);

        Task<InventoryDaily?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<bool> InventoryDateExistsAsync(
            long roomTypeId,
            DateTime inventoryDate,
            long? excludeId,
            CancellationToken cancellationToken);

        Task AddAsync(
            InventoryDaily entity,
            CancellationToken cancellationToken);

        void SetOriginalVersion(
            InventoryDaily entity,
            byte[] version);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
