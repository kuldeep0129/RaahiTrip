namespace Application.Dtos.Inventory
{
    public class InventoryBlockDto
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public long? InventoryUnitId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Quantity { get; set; }

        public string BlockReason { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}