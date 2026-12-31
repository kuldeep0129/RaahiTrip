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
    public class BookingStatusHistory : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [MaxLength(30)]
        public string? OldStatus { get; set; }

        [Required]
        [MaxLength(30)]
        public string NewStatus { get; set; } = string.Empty;

        [Required]
        public string ChangedBy { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime ChangedAt { get; set; }


        // Navigation Properties

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }

        [ForeignKey(nameof(ChangedBy))]
        public ApplicationUser? ChangeBy { get; set; }
    }
}
