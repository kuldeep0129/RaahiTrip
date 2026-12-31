
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IInventoryDailyService
    {
        Task<List<InventoryDailyDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryDailyDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken);

        Task<InventoryDailyDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<InventoryDailyDto> CreateAsync(
            InventoryDailyRequest request,
            CancellationToken cancellationToken);

        Task<InventoryDailyDto?> UpdateAsync(
            long id,
            InventoryDailyRequest request,
            CancellationToken cancellationToken);

        Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken);
    }
}
