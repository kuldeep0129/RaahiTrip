
namespace Domain.Entity.Model.Inventory
{
    public class InventoryUnit
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public string UnitCode { get; set; } = string.Empty;

        public string UnitName { get; set; } = string.Empty;

        public string? FloorOrZone { get; set; }

        public string PhysicalStatus { get; set; } = "AVAILABLE";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
