using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingItemRepository
    {
        Task<bool> BookingExistsAsync(int bookingId, string? customerId, CancellationToken ct);
        Task<List<BookingItemResponseDto>> GetListAsync(int bookingId, string? customerId, string? vendorId, CancellationToken ct);
        Task<BookingItemDetailDto?> GetByIdAsync(int id, string? customerId, string? vendorId, CancellationToken ct);
    }
}
