using Application.Dtos.Booking;
using Domain.Entity.Model.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repository.Booking
{
    public interface IBookingDocumentRepository : IBookingUnitOfWork
    {
        Task<Bookings?> GetBookingAsync(int bookingId, BookingScope scope, CancellationToken ct);
        Task<bool> OwnsAllItemsAsync(int bookingId, string vendorId, CancellationToken ct);
        Task<List<BookingDocument>> GetListAsync(int bookingId, bool activeOnly, CancellationToken ct);
        Task<BookingDocument?> GetAsync(int id, BookingScope scope, CancellationToken ct);
        Task AddAsync(BookingDocument document, CancellationToken ct);
    }
}
