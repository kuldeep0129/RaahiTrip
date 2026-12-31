using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Inventory;
using Domain.Entity.Model.Pricing;
using Domain.Entity.Model.Property;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Booking
{
    public class BookingItem : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }
        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }

        [Required]
        public int PropertyId { get; set; }
        [ForeignKey(nameof(PropertyId))]
        public Properties? Property { get; set; }

        [Required]
        public long RoomTypeId { get; set; }
        [ForeignKey(nameof(RoomTypeId))]
        public RoomType? RoomType { get; set; }

        [Required]
        public int RatePlanId { get; set; }
        [ForeignKey(nameof(RatePlanId))]
        public RatePlan? ratePlan {get; set; }

        [Required]
        public int Quantity { get; set; }

        public short Adults { get; set; }

        public short Children { get; set; }

        [Column(TypeName = "date")]
        public DateTime CheckInDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime CheckOutDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string ItemStatus { get; set; } = string.Empty;

        public ICollection<BookingGuests> Guests { get; set; }  = new List<BookingGuests>();

        public ICollection<BookingItemAllocations> Allocations { get; set; }  = new List<BookingItemAllocations>();

        public ICollection<BookingItemNights> Nights { get; set; }   = new List<BookingItemNights>();
    }
}
