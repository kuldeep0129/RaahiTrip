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
    public interface IBookingRepository
    {
        Task<Bookings?> GetAsync(int? id, string? number, string? customerId, string? vendorId, CancellationToken ct);
        Task<PagedResult<Bookings>> GetListAsync(PaginationRequestDto dto, BookingFilterDto filter, string? vendorId, bool activeOnly, CancellationToken ct);
        Task<bool> EventExistsAsync(long id, CancellationToken ct);
        Task<(long RoomTypeId, long PropertyId)?> GetRatePlanRoomAsync(int ratePlanId, CancellationToken ct);
        Task CreateAsync(Bookings booking, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
