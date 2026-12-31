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
    public class BookingItemNightRepository : BookingRepositoryBase, IBookingItemNightRepository
    {
        public BookingItemNightRepository(ApplicationDbContext context) : base(context) { }

        public Task<bool> ItemExistsAsync(int bookingItemId, BookingScope scope, CancellationToken ct) =>
            _context.BookingItems.ForScope(scope).AnyAsync(i => i.Id == bookingItemId, ct);

        public Task<List<BookingItemNightDto>> GetListAsync(int bookingItemId, CancellationToken ct) =>
            _context.Set<BookingItemNights>().AsNoTracking()
                .Where(n => n.BookingItemId == bookingItemId && n.IsActive)
                .OrderBy(n => n.StayDate)
                .Select(n => new BookingItemNightDto
                {
                    StayDate = n.StayDate,
                    BasePrice = n.BasePrice,
                    ExtraAdultPrice = n.ExtraAdultPrice,
                    ExtraChildPrice = n.ExtraChildPrice,
                    TaxPercentage = n.TaxPercentage,
                    TaxAmount = n.TaxAmount,
                    TotalAmount = n.TotalAmount
                })
                .ToListAsync(ct);
    }
}
