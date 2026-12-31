using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Booking
{
    public class BookingCancellations : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(30)]
        public string CancellationNumber { get; set; } = string.Empty;

        [Required]
        public string RequestedBy { get; set; }

        [Required]
        [MaxLength(500)]
        public string CancellationReason { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundEligibleAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string CancellationStatus { get; set; } = string.Empty;

        public DateTime? ProcessedAt { get; set; }



        // Navigation Property

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }

        [ForeignKey(nameof(RequestedBy))]
        public ApplicationUser? Requested { get; set; }
    }
}
