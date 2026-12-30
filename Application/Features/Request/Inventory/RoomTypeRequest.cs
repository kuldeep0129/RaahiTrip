
using System.ComponentModel.DataAnnotations;

namespace Application.Features.Request.Inventory
{
    public class RoomTypeRequest
    {
        [Required]
        [Range(1, long.MaxValue)]
        public long PropertyId { get; set; }

        [Required]
        [Range(1, long.MaxValue)]
        public long AccommodationTypeId { get; set; }

        [Required]
        [StringLength(150)]
        public string RoomTypeName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RoomTypeCode { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [RegularExpression("^(UNIT|QUANTITY)$",
            ErrorMessage = "InventoryMode must be UNIT or QUANTITY.")]
        public string InventoryMode { get; set; } = string.Empty;

        [Range(0, short.MaxValue)]
        public short MaxAdults { get; set; }

        [Range(0, short.MaxValue)]
        public short MaxChildren { get; set; }

        [Range(1, short.MaxValue)]
        public short TotalCapacity { get; set; }

        public string? BedConfiguration { get; set; }

        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal? SizeSqFt { get; set; }

        [Range(1, short.MaxValue)]
        public short BaseOccupancy { get; set; }
    }
}
