using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public sealed record BookingScope(string? CustomerId, string? VendorId)
    {
        public static BookingScope Admin { get; } = new(null, null);
        public static BookingScope Customer(string userId) => new(userId, null);
        public static BookingScope Vendor(string userId) => new(null, userId);
        public bool IsAdmin => CustomerId == null && VendorId == null;
    }
}
