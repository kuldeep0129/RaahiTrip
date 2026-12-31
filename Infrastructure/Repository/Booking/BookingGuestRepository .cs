using Application.Interface.Repository.Booking;
using Domain.Entity.Model.Booking;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Booking
{
    public class BookingGuestRepository : IBookingGuestRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingGuestRepository(ApplicationDbContext context) => _context = context;

        public Task<BookingItem?> GetItemAsync(int bookingItemId, string? customerId, string? vendorId, CancellationToken ct)
        {
            IQueryable<BookingItem> query = _context.BookingItems.AsNoTracking()
                .Include(i => i.Booking)
                .Where(i => i.Id == bookingItemId);

            if (customerId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Booking.UserId == customerId);

            if (vendorId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Property!.userId == vendorId);

            return query.FirstOrDefaultAsync(ct);
        }

        public Task<BookingGuests?> GetGuestAsync(int id, string customerId, CancellationToken ct) =>
            _context.Set<BookingGuests>().FirstOrDefaultAsync(g => g.Id == id && g.IsActive &&
                g.BookingItem!.Booking!.UserId == customerId && g.BookingItem.Booking.IsActive, ct);

        public Task<List<BookingGuests>> GetGuestsAsync(int bookingItemId, bool activeOnly, CancellationToken ct) =>
            _context.Set<BookingGuests>().AsNoTracking()
                .Where(g => g.BookingItemId == bookingItemId && (!activeOnly || g.IsActive))
                .OrderBy(g => g.Id)
                .ToListAsync(ct);

        public async Task AddAsync(BookingGuests guest, CancellationToken ct) =>
            await _context.Set<BookingGuests>().AddAsync(guest, ct);

        public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

        // Do parallel requests capacity limit cross na kar sakein
        public async Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> action, CancellationToken ct)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var result = await action();
            await transaction.CommitAsync(ct);
            return result;
        }
    }
}
