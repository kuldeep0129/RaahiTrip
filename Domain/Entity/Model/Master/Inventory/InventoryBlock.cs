namespace Domain.Entity.Model.Inventory
{
    public class InventoryBlock
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public long? InventoryUnitId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Quantity { get; set; }

        public string BlockReason { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}