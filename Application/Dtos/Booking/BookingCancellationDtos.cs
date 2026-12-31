using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{

    public class CreateCancellationDto
    {
        [Range(1, int.MaxValue)]
        public int BookingId { get; set; }

        [Required, EnumDataType(typeof(BookingCancellationReason))]
        public BookingCancellationReason? Reason { get; set; }

        [StringLength(400)]
        public string? Remarks { get; set; }
    }

    public class ProcessCancellationDto
    {
        [Required, EnumDataType(typeof(BookingCancellationStatus))]
        public BookingCancellationStatus? Status { get; set; }

        // Sirf Approved ke time, policy amount ko override karne ke liye
        [Range(0, 100000000)]
        public decimal? RefundAmount { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }

    public class CancellationResponseDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string CancellationNumber { get; set; } = string.Empty;
        public string? RequestedBy { get; set; }
        public string CancellationReason { get; set; } = string.Empty;
        public decimal RefundEligibleAmount { get; set; }
        public string CancellationStatus { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
