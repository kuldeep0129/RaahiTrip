using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingGuestRepository
    {
        // customerId / vendorId dono null = Admin
        Task<BookingItem?> GetItemAsync(int bookingItemId, string? customerId, string? vendorId, CancellationToken ct);
        Task<BookingGuests?> GetGuestAsync(int id, string customerId, CancellationToken ct);
        Task<List<BookingGuests>> GetGuestsAsync(int bookingItemId, bool activeOnly, CancellationToken ct);
        Task AddAsync(BookingGuests guest, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
        Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> action, CancellationToken ct);
    }
}
