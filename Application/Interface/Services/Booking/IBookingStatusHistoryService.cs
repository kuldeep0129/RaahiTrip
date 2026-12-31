using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingStatusHistoryService
    {
        Task<ApiResponse<object>> GetListAsync(int bookingId, BookingScope scope, CancellationToken ct);
    }
}
