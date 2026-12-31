using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class BookingStatusHistoryDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string? OldStatus { get; set; }
        public string NewStatus { get; set; } = string.Empty;
        public string ActorType { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }

        // Sirf admin ko milte hain
        public string? ChangedBy { get; set; }
        public string? Remarks { get; set; }
    }
}
