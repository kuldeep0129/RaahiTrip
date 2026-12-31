using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Booking
{
    public static class BookingGuestRules
    {
        // Vendor ko guest details sirf in booking statuses me dikhengi
        public static readonly string[] VendorVisibleStatuses =
        {
            nameof(BookingStatus.Confirmed),
            nameof(BookingStatus.PartiallyConfirmed),
            nameof(BookingStatus.Completed)
        };
    }
}
