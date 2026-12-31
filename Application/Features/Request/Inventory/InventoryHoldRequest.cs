namespace Application.Features.Request.Inventory
{
    public class InventoryHoldRequest
    {
        public long? BookingId { get; set; }

        public long RoomTypeId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Quantity { get; set; }

        public DateTime ExpiresAt { get; set; }
    }
}