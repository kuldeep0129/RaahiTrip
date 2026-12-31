using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IInventoryBlockService
    {
        Task<List<InventoryBlockDto>> GetAllAsync();

        Task<List<InventoryBlockDto>> GetByRoomTypeIdAsync(long roomTypeId);

        Task<InventoryBlockDto?> GetByIdAsync(long id);

        Task<InventoryBlockDto> CreateAsync(InventoryBlockRequest request);

        Task<InventoryBlockDto> UpdateAsync(
            long id,
            InventoryBlockRequest request);

        Task<bool> UpdateStatusAsync(long id, bool isActive);
    }
}