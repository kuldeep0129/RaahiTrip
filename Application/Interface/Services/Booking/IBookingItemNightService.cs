using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingItemNightService
    {
        Task<ApiResponse<object>> GetListAsync(int bookingItemId, BookingScope scope, CancellationToken ct);
    }
}
