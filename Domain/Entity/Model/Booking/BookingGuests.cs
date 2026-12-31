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
    public class BookingGuests : BaseDbModel
    {
        [Key]
        public int Id { get; set; }


        [Required]
        public int BookingItemId { get; set; }

        [ForeignKey(nameof(BookingItemId))]
        public BookingItem? BookingItem { get; set; }

        [Required]
        [MaxLength(150)]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string GuestType { get; set; } = string.Empty;

        public short? Age { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(30)]
        public string? IDType { get; set; }

        [MaxLength(500)]
        public string? IDNumberEncrypted { get; set; }



    }
}
