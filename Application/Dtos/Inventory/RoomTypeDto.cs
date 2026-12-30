
namespace Application.Dtos.Inventory
{
    public class RoomTypeDto
    {
        public long Id { get; set; }

        public long PropertyId { get; set; }

        public long AccommodationTypeId { get; set; }

        public string RoomTypeName { get; set; } = string.Empty;

        public string RoomTypeCode { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string InventoryMode { get; set; } = string.Empty;

        public short MaxAdults { get; set; }

        public short MaxChildren { get; set; }

        public short TotalCapacity { get; set; }

        public string? BedConfiguration { get; set; }

        public decimal? SizeSqFt { get; set; }

        public short BaseOccupancy { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
