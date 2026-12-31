using Application.Common.SystemMessage;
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
    public class BookingItemService : IBookingItemService
    {
        private readonly IBookingItemRepository _repo;

        public BookingItemService(IBookingItemRepository repo) => _repo = repo;

        public async Task<ApiResponse<object>> GetListAsync(int bookingId, string? customerId, string? vendorId, CancellationToken ct)
        {
            if (bookingId <= 0) return Fail(400, AppMessages.InvalidId);

            var items = await _repo.GetListAsync(bookingId, customerId, vendorId, ct);

            // Vendor: apni property ka item nahi to 404 (booking exist karti hai ye bhi leak na ho)
            if (items.Count == 0 &&
                (vendorId != null || !await _repo.BookingExistsAsync(bookingId, customerId, ct)))
                return Fail(404, AppMessages.RecordNotFound);

            return Ok(items);
        }

        public async Task<ApiResponse<object>> GetByIdAsync(int id, string? customerId, string? vendorId, CancellationToken ct)
        {
            if (id <= 0) return Fail(400, AppMessages.InvalidId);

            var item = await _repo.GetByIdAsync(id, customerId, vendorId, ct);
            return item == null ? Fail(404, AppMessages.RecordNotFound) : Ok(item);
        }

        private static ApiResponse<object> Ok(object data) =>
            new() { Success = true, StatusCode = 200, Message = AppMessages.RecordFetchSuccess, Data = data };

        private static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
