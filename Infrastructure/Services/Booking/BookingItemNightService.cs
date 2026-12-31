using Application.Common.SystemMessage;
using Application.Dtos.Booking;
using Application.Dtos.Common;
using Application.Interface.Repository.Booking;
using Application.Interface.Services.Booking;
using Infrastructure.Repository.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public class BookingItemNightService : BaseService, IBookingItemNightService
    {
        private readonly IBookingItemNightRepository _repo;

        public BookingItemNightService(IBookingItemNightRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> GetListAsync(int bookingItemId, BookingScope scope, CancellationToken ct)
        {
            if (!await _repo.ItemExistsAsync(bookingItemId, scope, ct))
                return Fail(404, AppMessages.RecordNotFound);

            var nights = await _repo.GetListAsync(bookingItemId, ct);
            return Ok(new BookingItemNightsResponseDto
            {
                BookingItemId = bookingItemId,
                TotalNights = nights.Count,
                SubTotal = nights.Sum(n => n.BasePrice + n.ExtraAdultPrice + n.ExtraChildPrice),
                TaxTotal = nights.Sum(n => n.TaxAmount),
                GrandTotal = nights.Sum(n => n.TotalAmount),
                Nights = nights
            });
        }

      
    }
}
