
namespace Domain.Entity.Model.Inventory
{
    public class InventoryDaily
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public DateTime InventoryDate { get; set; }

        public int TotalUnits { get; set; }

        public int BlockedUnits { get; set; } = 0;

        public int HeldUnits { get; set; } = 0;

        public int BookedUnits { get; set; } = 0;

        public byte[] Version { get; set; } = Array.Empty<byte>();

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
