
using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Inventory
{
    [Table("RoomTypes", Schema = "Inventory")]
    public class RoomType : BaseDbModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long PropertyId { get; set; }

        public long AccommodationTypeId { get; set; }

        [Required]
        [MaxLength(150)]
        public string RoomTypeName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string RoomTypeCode { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [MaxLength(30)]
        public string InventoryMode { get; set; } = string.Empty;

        public short MaxAdults { get; set; }

        public short MaxChildren { get; set; }

        public short TotalCapacity { get; set; }

        // JSON data stored as NVARCHAR(MAX)
        public string? BedConfiguration { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? SizeSqFt { get; set; }

        public short BaseOccupancy { get; set; }
    }
}
