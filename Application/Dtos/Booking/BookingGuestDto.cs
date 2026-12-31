using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class UpdateBookingGuestDto
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string GuestName { get; set; } = string.Empty;

        [Required, EnumDataType(typeof(BookingGuestType))]
        public BookingGuestType? GuestType { get; set; }

        [Range(0, 120)]
        public short? Age { get; set; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Enter a valid phone number.")]
        public string? Phone { get; set; }

        // IDType aur IDNumber saath me bhejein. Dono khali = purani ID waisi hi rahegi.
        [EnumDataType(typeof(BookingDocumentType))]
        public BookingDocumentType? IDType { get; set; }

        [StringLength(30)]
        public string? IDNumber { get; set; }
    }

    public class CreateBookingGuestDto : UpdateBookingGuestDto
    {
        [Range(1, int.MaxValue)]
        public int BookingItemId { get; set; }
    }

    public class BookingGuestResponseDto
    {
        public int Id { get; set; }
        public int BookingItemId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string GuestType { get; set; } = string.Empty;
        public short? Age { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        public string? IDType { get; set; }
        public string? IDNumberMasked { get; set; }   // full number kabhi return nahi hota
        public bool IsActive { get; set; }
    }
}
