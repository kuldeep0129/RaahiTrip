namespace Application.Features.Request.Inventory
{
    public class InventoryBlockRequest
    {
        public long RoomTypeId { get; set; }

        public long? InventoryUnitId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Quantity { get; set; }

        public string BlockReason { get; set; } = string.Empty;
    }
}