
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;

namespace Application.Interface.Services.Inventory;

public interface IInventoryTransactionService
{
    Task<List<InventoryTransactionDto>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<List<InventoryTransactionDto>> GetByRoomTypeIdAsync(
        long roomTypeId,
        CancellationToken cancellationToken);

    Task<InventoryTransactionDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken);

    Task<InventoryTransactionDto> CreateAsync(
        InventoryTransactionRequest request,
        CancellationToken cancellationToken);

    Task<InventoryTransactionDto?> UpdateAsync(
        long id,
        UpdateInventoryTransactionRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken);
}
