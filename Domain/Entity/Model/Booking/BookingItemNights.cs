using Domain.Entity.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Booking
{
    public class BookingItemNights : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public int BookingItemId { get; set; }

        public DateTime StayDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraAdultPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraChildPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }


        // Navigation Property
        [ForeignKey(nameof(BookingItemId))]
        public virtual BookingItem? BookingItem { get; set; }
    }
}
