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
    public class BookingDocument : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(30)]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; }




        // Navigation Property

        [ForeignKey(nameof(BookingId))]
        public Bookings? Booking { get; set; }
    }
}
