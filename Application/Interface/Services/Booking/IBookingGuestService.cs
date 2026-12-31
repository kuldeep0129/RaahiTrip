using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingGuestService
    {
        Task<ApiResponse<object>> CreateAsync(CreateBookingGuestDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> UpdateAsync(int id, UpdateBookingGuestDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> DeleteAsync(int id, string userId, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(int bookingItemId, string? customerId, string? vendorId, CancellationToken ct);
    }
}
