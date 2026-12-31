using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingItemService
    {
        Task<ApiResponse<object>> GetListAsync(int bookingId, string? customerId, string? vendorId, CancellationToken ct);
        Task<ApiResponse<object>> GetByIdAsync(int id, string? customerId, string? vendorId, CancellationToken ct);
    }
}
