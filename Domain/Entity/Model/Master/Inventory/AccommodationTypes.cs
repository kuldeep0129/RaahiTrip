
using Domain.Entity.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Model.Inventory
{
    [Table("AccommodationTypes", Schema = "Inventory")]
    public class AccommodationType : BaseDbModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string TypeCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string InventoryMode { get; set; } = string.Empty;
    }
}
