
namespace Application.Features.Request.Inventory
{
    public class InventoryUnitRequest
    {
        public long RoomTypeId { get; set; }

        public string UnitCode { get; set; } = string.Empty;

        public string UnitName { get; set; } = string.Empty;

        public string? FloorOrZone { get; set; }

        public string PhysicalStatus { get; set; } = "AVAILABLE";
    }
}
