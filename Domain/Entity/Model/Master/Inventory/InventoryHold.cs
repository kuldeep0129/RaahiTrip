namespace Domain.Entity.Model.Inventory
{
    public class InventoryHold
    {
        public long Id { get; set; }

        public long? BookingId { get; set; }

        public long RoomTypeId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Quantity { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string HoldStatus { get; set; } = "ACTIVE";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}