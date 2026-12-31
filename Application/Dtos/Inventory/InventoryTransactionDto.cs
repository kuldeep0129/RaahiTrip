
namespace Application.Dtos.Inventory;

public class InventoryTransactionDto
{
    public long Id { get; set; }

    public long RoomTypeId { get; set; }

    public long? BookingItemId { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }

    public int Quantity { get; set; }

    public string ReferenceType { get; set; } = string.Empty;

    public long? ReferenceId { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; }
}
