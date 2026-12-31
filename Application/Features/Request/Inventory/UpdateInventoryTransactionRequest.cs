
namespace Application.Features.Request.Inventory;

public class UpdateInventoryTransactionRequest
{
    public string ReferenceType { get; set; } = string.Empty;

    public long? ReferenceId { get; set; }

    public string? Remarks { get; set; }
}
