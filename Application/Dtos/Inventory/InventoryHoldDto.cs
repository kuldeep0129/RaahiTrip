namespace Application.Dtos.Inventory
{
    public class InventoryHoldDto
    {
        public long Id { get; set; }

        public long? BookingId { get; set; }

        public long RoomTypeId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Quantity { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string HoldStatus { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}