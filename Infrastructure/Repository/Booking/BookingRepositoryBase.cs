using Application.Dtos.Booking;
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
    public abstract class BookingRepositoryBase : IBookingUnitOfWork
    {
        protected readonly ApplicationDbContext _context;

        protected BookingRepositoryBase(ApplicationDbContext context) => _context = context;

        public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

        public async Task<T> ExecuteSerializableAsync<T>(Func<Task<T>> action, CancellationToken ct)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var result = await action();
            await transaction.CommitAsync(ct);
            return result;
        }
    }

    public static class BookingScopeExtensions
    {
        public static IQueryable<Bookings> ForScope(this IQueryable<Bookings> query, BookingScope scope)
        {
            if (scope.CustomerId != null)
                query = query.Where(b => b.IsActive && b.UserId == scope.CustomerId);

            if (scope.VendorId != null)
                query = query.Where(b => b.IsActive &&
                    b.BookingItems.Any(i => i.IsActive && i.Property!.userId == scope.VendorId));

            return query;
        }

        public static IQueryable<BookingItem> ForScope(this IQueryable<BookingItem> query, BookingScope scope)
        {
            if (scope.CustomerId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Booking.UserId == scope.CustomerId);

            if (scope.VendorId != null)
                query = query.Where(i => i.IsActive && i.Booking!.IsActive && i.Property!.userId == scope.VendorId);

            return query;
        }
    }
}
