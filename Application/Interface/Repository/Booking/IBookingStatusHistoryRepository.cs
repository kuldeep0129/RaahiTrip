using Application.Dtos.Booking;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingStatusHistoryRepository
    {
        Task<string?> GetBookingOwnerAsync(int bookingId, BookingScope scope, CancellationToken ct);
        Task<List<BookingStatusHistory>> GetListAsync(int bookingId, CancellationToken ct);
        Task<ILookup<string, string>> GetRolesAsync(List<string> userIds, CancellationToken ct);
    }
}
