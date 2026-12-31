using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using Domain.Entity.Model.Master.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Booking
{
    public class Bookings : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string BookingNumber { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public long? EventId { get; set; }
        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [MaxLength(30)]
        public string? BookingSource { get; set; }

        [Required]
        [MaxLength(30)]
        public string BookingStatus { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "char(3)")]
        public string CurrencyCode { get; set; } = "INR";

        [Column(TypeName = "date")]
        public DateTime CheckInDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime CheckOutDate { get; set; }

        public short TotalGuests { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [MaxLength(1000)]
        public string? SpecialRequests { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        // Navigation Properties

        public ICollection<BookingItem> BookingItems { get; set; }   = new List<BookingItem>();

        public ICollection<BookingStatusHistory> StatusHistories { get; set; } = new List<BookingStatusHistory>();

        public ICollection<BookingCancellations> Cancellations { get; set; }  = new List<BookingCancellations>();

        public ICollection<BookingDocument> Documents { get; set; } = new List<BookingDocument>();
    }
}
