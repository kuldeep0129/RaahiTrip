using Domain.Entity.Common;
using Domain.Entity.Model.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Booking
{
    public class BookingItemAllocations : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingItemId { get; set; }

        [Required]
        public long InventoryUnitId { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime AssignedFrom { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime AssignedTo { get; set; }



        // Navigation Properties

        [ForeignKey(nameof(BookingItemId))]
        public BookingItem? BookingItem { get; set; }

        [ForeignKey(nameof(InventoryUnitId))]
        public InventoryUnit? InventoryUnit { get; set; }
    }
}
