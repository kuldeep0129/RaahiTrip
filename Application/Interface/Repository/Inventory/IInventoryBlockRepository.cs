using Domain.Entity.Model.Inventory;

namespace Application.Interface.Repository.Inventory
{
    public interface IInventoryBlockRepository
    {
        Task<List<InventoryBlock>> GetAllAsync();

        Task<List<InventoryBlock>> GetByRoomTypeIdAsync(long roomTypeId);

        Task<InventoryBlock?> GetByIdAsync(long id);

        Task<bool> RoomTypeExistsAsync(long roomTypeId);

        Task<bool> InventoryUnitExistsAsync(
            long inventoryUnitId,
            long roomTypeId);

        Task AddAsync(InventoryBlock entity);

        void Update(InventoryBlock entity);

        Task SaveChangesAsync();
    }
}