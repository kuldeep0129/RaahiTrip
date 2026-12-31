using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class BookingItemNightsResponseDto
    {
        public int BookingItemId { get; set; }
        public int TotalNights { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public List<BookingItemNightDto> Nights { get; set; } = new();
    }
}
