using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public class CreateBookingDto
    {
        public int RatePlanId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public long? EventId { get; set; }
        public BookingSource Source { get; set; } = BookingSource.Website;
        public string? SpecialRequests { get; set; }
        // Amount client se nahi lete, server calculate karta hai
    }

    public class UpdateSpecialRequestDto
    {
        public string? SpecialRequests { get; set; }
    }

    public class UpdateBookingStatusDto
    {
        public BookingStatus Status { get; set; }
    }

    public class BookingFilterDto
    {
        public BookingStatus? Status { get; set; }
        public string? UserId { get; set; }
        public DateTime? FromDate { get; set; }   // check-in date se filter
        public DateTime? ToDate { get; set; }
        public string? Search { get; set; }       // booking number
    }

    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public long? EventId { get; set; }
        public string? BookingSource { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public short TotalGuests { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal PaidAmount { get; set; }
        public string? SpecialRequests { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public bool IsActive { get; set; }
    }

}
