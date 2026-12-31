using Application.Dtos.Booking;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Booking
{
    public interface IBookingService
    {
        Task<ApiResponse<object>> CreateAsync(CreateBookingDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> GetAsync(int? id, string? number, string? customerId, string? vendorId, CancellationToken ct);
        Task<ApiResponse<object>> GetListAsync(PaginationRequestDto dto, BookingFilterDto filter, string? vendorId, bool activeOnly, CancellationToken ct);
        Task<ApiResponse<object>> UpdateSpecialRequestAsync(int id, UpdateSpecialRequestDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> UpdateStatusAsync(int id, UpdateBookingStatusDto dto, string userId, CancellationToken ct);
        Task<ApiResponse<object>> UpdateActiveStatusAsync(int id, CancellationToken ct);
    }
}
