using Application.Dtos.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingItemNightRepository
    {
        Task<bool> ItemExistsAsync(int bookingItemId, BookingScope scope, CancellationToken ct);
        Task<List<BookingItemNightDto>> GetListAsync(int bookingItemId, CancellationToken ct);
    }
}
