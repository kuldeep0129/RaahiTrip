using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IInventoryHoldService
    {
        Task<List<InventoryHoldDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryHoldDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<InventoryHoldDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<InventoryHoldDto> CreateAsync(
            InventoryHoldRequest request,
            CancellationToken cancellationToken);

        Task<InventoryHoldDto?> UpdateHoldStatusAsync(
            long id,
            string holdStatus,
            CancellationToken cancellationToken);
    }
}