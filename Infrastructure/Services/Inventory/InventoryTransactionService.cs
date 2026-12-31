
using Application.Dtos.Inventory;
using Application.Features.Request.Inventory;
using Application.Interface.Repository.Inventory;
using Application.Interface.Services.Inventory;
using Domain.Entity.Model.Inventory;

namespace Infrastructure.Services;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly IInventoryTransactionRepository _repository;

    public InventoryTransactionService(
        IInventoryTransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<InventoryTransactionDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var transactions = await _repository.GetAllAsync(cancellationToken);

        return transactions.Select(MapToDto).ToList();
    }

    public async Task<List<InventoryTransactionDto>> GetByRoomTypeIdAsync(
        long roomTypeId,
        CancellationToken cancellationToken)
    {
        if (roomTypeId <= 0)
            throw new ArgumentException("Invalid RoomTypeId.");

        var transactions = await _repository.GetByRoomTypeIdAsync(
            roomTypeId,
            cancellationToken);

        return transactions.Select(MapToDto).ToList();
    }

    public async Task<InventoryTransactionDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid transaction ID.");

        var transaction = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return transaction == null ? null : MapToDto(transaction);
    }

    public async Task<InventoryTransactionDto> CreateAsync(
        InventoryTransactionRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.RoomTypeId <= 0)
            throw new ArgumentException("RoomTypeId is required.");

        if (string.IsNullOrWhiteSpace(request.TransactionType))
            throw new ArgumentException("TransactionType is required.");

        if (request.TransactionType.Trim().Length > 30)
            throw new ArgumentException(
                "TransactionType cannot exceed 30 characters.");

        if (request.TransactionDate == default)
            throw new ArgumentException("TransactionDate is required.");

        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(request.ReferenceType))
            throw new ArgumentException("ReferenceType is required.");

        if (request.ReferenceType.Trim().Length > 50)
            throw new ArgumentException(
                "ReferenceType cannot exceed 50 characters.");

        if (request.Remarks?.Length > 500)
            throw new ArgumentException(
                "Remarks cannot exceed 500 characters.");

        var roomTypeExists = await _repository.RoomTypeExistsAsync(
            request.RoomTypeId,
            cancellationToken);

        if (!roomTypeExists)
            throw new ArgumentException(
                "RoomType does not exist or is inactive.");

        var entity = new InventoryTransaction
        {
            RoomTypeId = request.RoomTypeId,
            BookingItemId = request.BookingItemId,
            TransactionType = request.TransactionType.Trim().ToUpperInvariant(),
            TransactionDate = request.TransactionDate,
            Quantity = request.Quantity,
            ReferenceType = request.ReferenceType.Trim(),
            ReferenceId = request.ReferenceId,
            Remarks = string.IsNullOrWhiteSpace(request.Remarks)
                ? null
                : request.Remarks.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<InventoryTransactionDto?> UpdateAsync(
        long id,
        UpdateInventoryTransactionRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid transaction ID.");

        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ReferenceType))
            throw new ArgumentException("ReferenceType is required.");

        if (request.ReferenceType.Trim().Length > 50)
            throw new ArgumentException(
                "ReferenceType cannot exceed 50 characters.");

        if (request.Remarks?.Length > 500)
            throw new ArgumentException(
                "Remarks cannot exceed 500 characters.");

        var entity = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (entity == null)
            return null;

        // TransactionType, TransactionDate and Quantity are immutable.
        entity.ReferenceType = request.ReferenceType.Trim();
        entity.ReferenceId = request.ReferenceId;
        entity.Remarks = string.IsNullOrWhiteSpace(request.Remarks)
            ? null
            : request.Remarks.Trim();

        await _repository.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid transaction ID.");

        var entity = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (entity == null)
            return false;

        throw new InvalidOperationException(
            "Inventory transaction records cannot be deleted. " +
            "Create a reversal or adjustment transaction instead.");
    }

    private static InventoryTransactionDto MapToDto(
        InventoryTransaction entity)
    {
        return new InventoryTransactionDto
        {
            Id = entity.Id,
            RoomTypeId = entity.RoomTypeId,
            BookingItemId = entity.BookingItemId,
            TransactionType = entity.TransactionType,
            TransactionDate = entity.TransactionDate,
            Quantity = entity.Quantity,
            ReferenceType = entity.ReferenceType,
            ReferenceId = entity.ReferenceId,
            Remarks = entity.Remarks,
            CreatedAt = entity.CreatedAt
        };
    }
}
