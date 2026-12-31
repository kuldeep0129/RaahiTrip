
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory
{
    public interface IInventoryUnitService
    {
        Task<List<InventoryUnitDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<List<InventoryUnitDto>> GetByRoomTypeIdAsync(
            long roomTypeId,
            CancellationToken cancellationToken);

        Task<InventoryUnitDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<InventoryUnitDto> CreateAsync(
            InventoryUnitRequest request,
            CancellationToken cancellationToken);

        Task<InventoryUnitDto?> UpdateAsync(
            long id,
            InventoryUnitRequest request,
            CancellationToken cancellationToken);

        Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken);
    }
}
