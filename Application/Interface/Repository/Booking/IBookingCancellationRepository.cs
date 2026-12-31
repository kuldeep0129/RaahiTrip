using Application.Dtos.Booking;
using Application.Dtos.Common;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingCancellationRepository : IBookingUnitOfWork
    {
        // Items, allocations aur cancellation policy ke saath (tracked)
        Task<Bookings?> GetBookingAsync(int bookingId, BookingScope scope, CancellationToken ct);
        Task<bool> HasOpenRequestAsync(int bookingId, CancellationToken ct);
        Task<BookingCancellations?> GetForUpdateAsync(int id, CancellationToken ct);
        Task<CancellationResponseDto?> GetAsync(int id, BookingScope scope, CancellationToken ct);
        Task<PagedResult<CancellationResponseDto>> GetListAsync(PaginationRequestDto dto, string? status, BookingScope scope, CancellationToken ct);
        Task AddAsync(BookingCancellations cancellation, CancellationToken ct);
    }
}
