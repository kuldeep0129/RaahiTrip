
namespace Application.Features.Request.Inventory
{
    public class InventoryDailyRequest
    {
        public long RoomTypeId { get; set; }

        public DateTime InventoryDate { get; set; }

        public int TotalUnits { get; set; }

        // Update ke time concurrency check ke liye required.
        // Create ke time null rahega.
        public string? Version { get; set; }
    }
}
