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
    public class BookingStatusHistoryRepository : BookingRepositoryBase, IBookingStatusHistoryRepository
    {
        public BookingStatusHistoryRepository(ApplicationDbContext context) : base(context) { }

        public Task<string?> GetBookingOwnerAsync(int bookingId, BookingScope scope, CancellationToken ct) =>
            _context.Bookings.ForScope(scope)
                .Where(b => b.Id == bookingId)
                .Select(b => (string?)b.UserId)
                .FirstOrDefaultAsync(ct);

        public Task<List<BookingStatusHistory>> GetListAsync(int bookingId, CancellationToken ct) =>
            _context.Set<BookingStatusHistory>().AsNoTracking()
                .Where(h => h.BookingId == bookingId && h.IsActive)
                .OrderBy(h => h.ChangedAt).ThenBy(h => h.Id)
                .ToListAsync(ct);

        public async Task<ILookup<string, string>> GetRolesAsync(List<string> userIds, CancellationToken ct)
        {
            var rows = await (from ur in _context.UserRoles
                              join r in _context.Roles on ur.RoleId equals r.Id
                              where userIds.Contains(ur.UserId)
                              select new { ur.UserId, r.Name }).ToListAsync(ct);

            return rows.ToLookup(x => x.UserId, x => x.Name!);
        }
    }
}
