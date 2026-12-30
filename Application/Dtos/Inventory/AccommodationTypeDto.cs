
namespace Application.Dtos.Inventory
{
    public class AccommodationTypeDto
    {
        public long Id { get; set; }

        public string TypeName { get; set; } = string.Empty;

        public string TypeCode { get; set; } = string.Empty;

        public string InventoryMode { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
