
namespace Application.Dtos.Inventory
{
    public class InventoryDailyDto
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public DateTime InventoryDate { get; set; }

        public int TotalUnits { get; set; }

        public int BlockedUnits { get; set; }

        public int HeldUnits { get; set; }

        public int BookedUnits { get; set; }

        public int AvailableUnits { get; set; }

        public bool IsActive { get; set; }

        public string Version { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
