using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IInventoryHoldRepository
    {
        Task<List<InventoryHold>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryHold>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<InventoryHold?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> RoomTypeExistsAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<InventoryHold> CreateHoldAsync(
            InventoryHold entity,
            CancellationToken cancellationToken);

        Task<InventoryHold?> UpdateHoldStatusAsync(
            long id,
            string holdStatus,
            CancellationToken cancellationToken);
    }
}