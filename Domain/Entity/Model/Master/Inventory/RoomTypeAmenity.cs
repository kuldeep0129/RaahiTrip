namespace Domain.Entity.Model.Inventory
{
    public class RoomTypeAmenity
    {
        public long Id { get; set; }

        public long RoomTypeId { get; set; }

        public long AmenityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}