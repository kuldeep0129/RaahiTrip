
namespace Application.Dtos.Inventory
{
    public class InventoryUnitDto
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public string UnitCode { get; set; } = string.Empty;

        public string UnitName { get; set; } = string.Empty;

        public string? FloorOrZone { get; set; }

        public string PhysicalStatus { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
