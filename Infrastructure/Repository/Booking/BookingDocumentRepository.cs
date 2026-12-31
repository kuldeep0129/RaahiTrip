using Application.Dtos.Booking;
using Application.Interface.Repository.Booking;
using Domain.Entity.Model.Booking;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Booking
{
    public class BookingDocumentRepository : BookingRepositoryBase, IBookingDocumentRepository
    {
        public BookingDocumentRepository(ApplicationDbContext context) : base(context) { }

        public Task<Bookings?> GetBookingAsync(int bookingId, BookingScope scope, CancellationToken ct) =>
            _context.Bookings.AsNoTracking().ForScope(scope)
                .Include(b => b.BookingItems).ThenInclude(i => i.Property)
                .Include(b => b.BookingItems).ThenInclude(i => i.RoomType)
                .Include(b => b.BookingItems).ThenInclude(i => i.Guests)
                .AsSplitQuery()
                .FirstOrDefaultAsync(b => b.Id == bookingId, ct);

        public async Task<bool> OwnsAllItemsAsync(int bookingId, string vendorId, CancellationToken ct) =>
            !await _context.BookingItems.AnyAsync(i => i.BookingId == bookingId && i.IsActive &&
                i.Property!.userId != vendorId, ct);

        public Task<List<BookingDocument>> GetListAsync(int bookingId, bool activeOnly, CancellationToken ct) =>
            _context.Set<BookingDocument>().AsNoTracking()
                .Where(d => d.BookingId == bookingId && (!activeOnly || d.IsActive))
                .OrderByDescending(d => d.Id)
                .ToListAsync(ct);

        public Task<BookingDocument?> GetAsync(int id, BookingScope scope, CancellationToken ct)
        {
            var bookings = _context.Bookings.ForScope(scope);
            return _context.Set<BookingDocument>().AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive && bookings.Any(b => b.Id == d.BookingId), ct);
        }

        public async Task AddAsync(BookingDocument document, CancellationToken ct) =>
            await _context.Set<BookingDocument>().AddAsync(document, ct);
    }
}
